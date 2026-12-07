
Imports System.Windows
Imports System.Windows.Controls


Public Class SketchAreaRSS

    Public Event SketchEdited(sender As Object, skInfo As SketchResults)

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

    End Sub


    ''' <summary>
    ''' Sets or gets the currently displayed reaction sketch XML.
    ''' </summary>
    ''' 
    Public Shared Shadows ReadOnly ReactionSketchProperty As DependencyProperty =
        DependencyProperty.Register("ReactionSketch", GetType(String), GetType(SketchAreaRSS),
        New PropertyMetadata(AddressOf OnReactionSketchChanged))

    Public Property ReactionSketch() As String
        Get
            Return GetValue(ReactionSketchProperty)
        End Get
        Set(ByVal value As String)
            SetValue(ReactionSketchProperty, value)
        End Set
    End Property


    Private Shared Sub OnReactionSketchChanged(ByVal o As DependencyObject, ByVal e As DependencyPropertyChangedEventArgs)

        Dim skArea = DirectCast(o, SketchAreaRSS)

        With skArea

            .SketchInfo = DrawingEditor.GetSketchInfo(e.NewValue)
            If .SketchInfo IsNot Nothing Then
                .DrawReactionSketch()
                .blkClickInfo.Visibility = Visibility.Collapsed
            Else
                CType(.sketchViewbox.Child, Canvas).Children.Clear()
                .blkClickInfo.Visibility = Visibility.Visible
            End If

        End With

    End Sub


    ''' <summary>
    ''' Sets or gets the threshold for shrinking the reaction sketch in case the sketch height is smaller than the threshold.
    ''' </summary>
    ''' <returns></returns>
    Public Property ShrinkThreshold As Double = 650

    ''' <summary>
    ''' Sets or gets the ChemBytes Draw SketchResults info associated with the current 
    ''' reaction sketch.
    ''' </summary>
    ''' 
    Public Property SketchInfo As SketchResults


    ''' <summary>
    ''' Edit sketch after mouse click
    ''' </summary>
    ''' 
    Private Sub sketchGrid_MouseDown() Handles sketchGrid.PreviewMouseDown

        If SketchInfo Is Nothing Then
            EditSketch("")
        Else
            EditSketch(SketchInfo.NativeReactionXML)
        End If

    End Sub


    ''' <summary>
    ''' Displays the sketch editor after a mouse click.
    ''' </summary>
    ''' 
    Public Sub EditSketch(rxnSketch As String)

        Dim cbDraw As New DrawingEditor(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\Phoenix ELN Data")

        If cbDraw IsNot Nothing Then

            'get editor preferences from settings
            With cbDraw.DialogProperties
                .DialogPosition = New Point(My.Settings.CbDrawDialogPosition.X, My.Settings.CbDrawDialogPosition.Y)
                .DialogSize = New Size(My.Settings.CbDrawDialogSize.Width, My.Settings.CbDrawDialogSize.Height)
                .LastOpenFilePath = My.Settings.CbDrawLastOpenPathRSS
                .LastSaveFilePath = My.Settings.CbDrawLastSavePathRSS
                'set to RSS query mode (one reactant & one product, or component & arrow)
                .SketchValidation = EditorOptions.SketchConditions.RssQueryPlus
            End With

            'CORE
            Dim skInfo = cbDraw.DisplayDialog(rxnSketch, Window.GetWindow(Me), False)

            'save editor preferences to settings
            With My.Settings
                .CbDrawDialogPosition = New System.Drawing.Point(cbDraw.DialogProperties.DialogPosition.X, cbDraw.DialogProperties.DialogPosition.Y)
                .CbDrawDialogSize = New System.Drawing.Size(cbDraw.DialogProperties.DialogSize.Width, cbDraw.DialogProperties.DialogSize.Height)
                .CbDrawLastOpenPathRSS = cbDraw.DialogProperties.LastOpenFilePath
                .CbDrawLastSavePathRSS = cbDraw.DialogProperties.LastSaveFilePath
            End With

            'editor not cancelled?
            If skInfo IsNot Nothing Then

                SketchInfo = skInfo
                blkClickInfo.Visibility = Visibility.Collapsed

                DrawReactionSketch()

                RaiseEvent SketchEdited(Me, skInfo)

            End If

        End If

    End Sub



    ''' <summary>
    ''' Places the reaction sketch into its parent ViewBox.
    ''' </summary>
    ''' 
    Private Sub DrawReactionSketch()

        If SketchInfo IsNot Nothing Then

            Dim skCanvas = SketchInfo.SketchCanvas
            sketchViewbox.Child = SketchInfo.SketchCanvas

            If skCanvas.Height < ShrinkThreshold Then         'limit upscaling

                Dim canvasTopDiff = (ShrinkThreshold - skCanvas.Height) / 2
                Dim viewBoxDiff = canvasTopDiff * (sketchGrid.ActualHeight / ShrinkThreshold)
                sketchViewbox.Margin = New Thickness(viewBoxDiff)

            Else

                'reduce the native margin around the sketch in CBDraw canvas
                sketchViewbox.Margin = New Thickness(0, 0, 0, 0)

            End If

        End If

    End Sub


    ''' <summary>
    ''' Gets the rectangle surrounding all component rectangles of the rection sketch in the canvas 
    ''' coordinate system.
    ''' </summary>
    ''' <returns>Overall sketch rectangle.</returns>
    ''' 
    Private Function GetOverallSketchRect() As Rect

        Dim overallRect = SketchInfo.Reactants.First.BoundingRect

        For Each react In SketchInfo.Reactants
            overallRect.Union(react.BoundingRect)
        Next

        For Each prod In SketchInfo.Products
            overallRect.Union(prod.BoundingRect)
        Next

        Return overallRect

    End Function


End Class
