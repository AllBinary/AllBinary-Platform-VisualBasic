' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class TestingInputSingleton
        Inherits AllBinaryGameLayer
        Implements GameInputInterface
        Public f_inputProcessorArray As GameInputProcessor()
        Public f_testInputPaintable As PaintableInterface
        Public Shared f_instance As TestingInputSingleton

        Shared Sub New()
            TestingInputSingleton.f_instance = New TestingInputSingleton()
        End Sub

        Private Sub jfields_TestingInputSingleton()
            Me.f_inputProcessorArray = New GameInputProcessor((InputFactory.getInstance().f_MAX) - 1) {}
            Me.f_testInputPaintable = NullPaintable.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TestingInputSingleton
        Return TestingInputSingleton.f_instance
        End Function
    

        Public Sub New()
            MyBase.New(StringUtil.getInstance().f_EMPTY_STRING, RectangleFactory.f_SINGLETON, ViewPosition.getInstanceD())
            Me.jfields_TestingInputSingleton()
        
        GameInputProcessorUtil.init(Me.f_inputProcessorArray)
        End Sub
    

        Public Overridable Overloads Sub initInputProcessors()
        End Sub
    

        Public Overridable Overloads Sub initInputProcessorsForTestInput(ByVal aTestInputInterface As TestInputInterface)
        Dim testInputInterface_ As TestInputInterface = aTestInputInterface
        Me.f_testInputPaintable = testInputInterface_
        Me.f_inputProcessorArray(Canvas.f_UP) = New TestingInputSingleton_jAnon1(Me, testInputInterface_)
        Me.f_inputProcessorArray(Canvas.f_DOWN) = New TestingInputSingleton_jAnon2(Me, testInputInterface_)
        Me.f_inputProcessorArray(Canvas.f_LEFT) = New TestingInputSingleton_jAnon3(Me, testInputInterface_)
        Me.f_inputProcessorArray(Canvas.f_RIGHT) = New TestingInputSingleton_jAnon4(Me, testInputInterface_)
        Me.f_inputProcessorArray(Canvas.f_KEY_NUM7) = New TestingInputSingleton_jAnon5(Me, testInputInterface_)
        Me.f_inputProcessorArray(Canvas.f_KEY_NUM9) = New TestingInputSingleton_jAnon6(Me, testInputInterface_)
        GameInputProcessorUtil.init(Me.f_inputProcessorArray)
        End Sub
    

        Public Overridable Overloads Sub processInputList(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal list As BasicArrayList)
        Dim key As Integer = 0
        Dim gameKeyEvent_ As GameKeyEvent = Nothing
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            gameKeyEvent_ = (CType(list.f_objectArray(index), GameKeyEvent))
            key = gameKeyEvent_.getKey()
            Me.f_inputProcessorArray(key).processEvent(allbinaryLayerManager_, GameKeyEvent.f_NONE)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub processInput(ByVal allbinaryLayerManager_ As AllBinaryLayerManager)
        Me.processInputList(allbinaryLayerManager_, Me.getGameKeyEventList())
        Me.getGameKeyEventList().clear()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_testInputPaintable.paint(graphics_)
        End Sub
    

        Public Overloads Overrides Function implmentsGameInputInterface() As Boolean
        Return True
        End Function

        Private Sub jimpl_GameInputInterface_processInput_1(ByVal jp0 As AllBinaryLayerManager) Implements GameInputInterface.processInput
            Me.processInput(jp0)
        End Sub

        Private Sub jimpl_GameInputInterface_initInputProcessors_2() Implements GameInputInterface.initInputProcessors
            Me.initInputProcessors()
        End Sub

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

    Public Class TestingInputSingleton_jAnon1
        Inherits GameInputProcessor
        Public jouter As TestingInputSingleton
        Public jc_testInputInterface As TestInputInterface

        Public Sub New(ByVal jouter As TestingInputSingleton, ByVal jc_testInputInterface As TestInputInterface)
            MyBase.New()
            Me.jouter = jouter
            Me.jc_testInputInterface = jc_testInputInterface
        End Sub

        Public Overloads Overrides Sub processEvent(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
                Me.jc_testInputInterface.up()
        End Sub
    End Class

    Public Class TestingInputSingleton_jAnon2
        Inherits GameInputProcessor
        Public jouter As TestingInputSingleton
        Public jc_testInputInterface As TestInputInterface

        Public Sub New(ByVal jouter As TestingInputSingleton, ByVal jc_testInputInterface As TestInputInterface)
            MyBase.New()
            Me.jouter = jouter
            Me.jc_testInputInterface = jc_testInputInterface
        End Sub

        Public Overloads Overrides Sub processEvent(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
                Me.jc_testInputInterface.down()
        End Sub
    End Class

    Public Class TestingInputSingleton_jAnon3
        Inherits GameInputProcessor
        Public jouter As TestingInputSingleton
        Public jc_testInputInterface As TestInputInterface

        Public Sub New(ByVal jouter As TestingInputSingleton, ByVal jc_testInputInterface As TestInputInterface)
            MyBase.New()
            Me.jouter = jouter
            Me.jc_testInputInterface = jc_testInputInterface
        End Sub

        Public Overloads Overrides Sub processEvent(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
                Me.jc_testInputInterface.left()
        End Sub
    End Class

    Public Class TestingInputSingleton_jAnon4
        Inherits GameInputProcessor
        Public jouter As TestingInputSingleton
        Public jc_testInputInterface As TestInputInterface

        Public Sub New(ByVal jouter As TestingInputSingleton, ByVal jc_testInputInterface As TestInputInterface)
            MyBase.New()
            Me.jouter = jouter
            Me.jc_testInputInterface = jc_testInputInterface
        End Sub

        Public Overloads Overrides Sub processEvent(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
                Me.jc_testInputInterface.right()
        End Sub
    End Class

    Public Class TestingInputSingleton_jAnon5
        Inherits GameInputProcessor
        Public jouter As TestingInputSingleton
        Public jc_testInputInterface As TestInputInterface

        Public Sub New(ByVal jouter As TestingInputSingleton, ByVal jc_testInputInterface As TestInputInterface)
            MyBase.New()
            Me.jouter = jouter
            Me.jc_testInputInterface = jc_testInputInterface
        End Sub

        Public Overloads Overrides Sub processEvent(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
                Me.jc_testInputInterface.strafeLeft()
        End Sub
    End Class

    Public Class TestingInputSingleton_jAnon6
        Inherits GameInputProcessor
        Public jouter As TestingInputSingleton
        Public jc_testInputInterface As TestInputInterface

        Public Sub New(ByVal jouter As TestingInputSingleton, ByVal jc_testInputInterface As TestInputInterface)
            MyBase.New()
            Me.jouter = jouter
            Me.jc_testInputInterface = jc_testInputInterface
        End Sub

        Public Overloads Overrides Sub processEvent(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal gameKeyEvent_ As GameKeyEvent)
                Me.jc_testInputInterface.strafeRight()
        End Sub
    End Class

End Namespace

