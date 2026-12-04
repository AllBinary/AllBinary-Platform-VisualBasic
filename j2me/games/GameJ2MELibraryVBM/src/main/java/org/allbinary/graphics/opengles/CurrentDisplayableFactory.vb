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

    Public Class CurrentDisplayableFactory
        Public f_commonStrings As CommonStrings
        Public f_canvasStrings As CanvasStrings
        Public f_stringUtil As StringUtil
        Public f_SET_DISPLAYABLE As String
        Public f_SET_RUNNABLE As String
        Public f_CLEAR_RUNNABLE As String
        Public f_SET_USED_RUNNABLE As String
        Public f_RUNNABLE_u8 As String
        Public f_RUNNABLE_WAS_ALREADY_IN_USE As String
        Public f_DEFAULT_CHILD_NAME_LIST As BasicArrayList
        Public f_displayable As Displayable
        Public f_openGlReadydisplayable As Displayable
        Public f_runnable_u0 As GameRunnable
        Public f_usedRunnable As GameRunnable
        Public Shared f_instance As CurrentDisplayableFactory

        Shared Sub New()
            CurrentDisplayableFactory.f_instance = New CurrentDisplayableFactory()
        End Sub

        Private Sub jfields_CurrentDisplayableFactory()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_canvasStrings = CanvasStrings.getInstance()
            Me.f_stringUtil = StringUtil.getInstance()
            Me.f_SET_DISPLAYABLE = "setDisplayable"
            Me.f_SET_RUNNABLE = "setRunnable"
            Me.f_CLEAR_RUNNABLE = "clearRunnable"
            Me.f_SET_USED_RUNNABLE = "setUsedRunnable"
            Me.f_RUNNABLE_u8 = "Runnable: "
            Me.f_RUNNABLE_WAS_ALREADY_IN_USE = "Runnable was already in use: "
            Me.f_DEFAULT_CHILD_NAME_LIST = New BasicArrayListD()
            Me.f_displayable = NullDisplayable.getInstance()
            Me.f_openGlReadydisplayable = NullDisplayable.getInstance()
            Me.f_runnable_u0 = NullWaitGameRunnable.getInstance()
            Me.f_usedRunnable = NullWaitGameRunnable.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CurrentDisplayableFactory
        Return CurrentDisplayableFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_CurrentDisplayableFactory()
        Me.f_DEFAULT_CHILD_NAME_LIST.add(Me.f_canvasStrings.f_ABOUT)
        Me.f_DEFAULT_CHILD_NAME_LIST.add(Me.f_canvasStrings.f_OPTIONS)
        Me.f_DEFAULT_CHILD_NAME_LIST.add(GameInputMappingCanvas.f_NAME)
        Me.f_DEFAULT_CHILD_NAME_LIST.add(GameInputMappingInstructionsCanvas.f_NAME)
        Me.f_DEFAULT_CHILD_NAME_LIST.add(HighScoresCanvas.f_NAME)
        End Sub
    

        Public Overridable Overloads Sub setMyCanvas(ByVal displayable_ As MyCanvas)
        If TypeOf Me.f_displayable Is MyCanvas Then
            If displayable_.hasChild(CType(Me.f_displayable, MyCanvas)) Then
                PreLogUtil.put(JR.toString(New StringMaker().append("Child Displayable is already set for: ").append(Me.f_stringUtil.toString(displayable_))), Me, Me.f_SET_DISPLAYABLE)
                Return
            End If
        End If
        Me.setDisplayable(displayable_)
        End Sub
    

        Public Overridable Overloads Sub setDisplayable(ByVal displayable_ As Displayable)
        Me.f_displayable = displayable_
        Me.setOpenGlReadydisplayable(displayable_)
        End Sub
    

        Public Overridable Overloads Sub setOpenGlReadydisplayable(ByVal openGlReadydisplayable As Displayable)
        Me.f_openGlReadydisplayable = openGlReadydisplayable
        Me.update()
        End Sub
    

        Public Overridable Overloads Function getOpenGlReadydisplayable() As Displayable
        Return Me.f_openGlReadydisplayable
        End Function
    

        Public Overridable Overloads Sub setRunnable(ByVal runnable_ As GameRunnable)
        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_RUNNABLE_u8).append(Me.f_stringUtil.toString(runnable_))), Me, Me.f_SET_RUNNABLE)
        Me.f_runnable_u0 = runnable_
        If Not JR.same(Me.f_usedRunnable, Me.f_runnable_u0) Then
            Me.update()
        Else
            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_RUNNABLE_WAS_ALREADY_IN_USE).append(Me.f_stringUtil.toString(runnable_))), Me, Me.f_SET_RUNNABLE)
        End If
        End Sub
    

        Public Overridable Overloads Sub clearRunnable()
        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_RUNNABLE_u8).append(Me.f_stringUtil.toString(NullRunnable.getInstance()))), Me, Me.f_CLEAR_RUNNABLE)
        Me.setUsedRunnable(NullWaitGameRunnable.getInstance())
        End Sub
    

        Public Overloads Sub update()
        If True Then
            Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
            Dim features_ As Features = Features.getInstance()
            Dim stringMaker_ As StringMaker = New StringMaker()
            stringMaker_.append(Me.f_stringUtil.toString(Me.f_openGlReadydisplayable))
            If SWTUtil.f_isSWT AndAlso (Not (features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL))) Then
                PreLogUtil.put(JR.toString(stringMaker_.append(commonSeps_.f_SPACE).append(SWTUtil.f_SWT).append(commonSeps_.f_SPACE).append(Me.f_RUNNABLE_u8).append(Me.f_stringUtil.toString(NullRunnable.getInstance()))), Me, Me.f_commonStrings.f_UPDATE)
                Me.setUsedRunnable(NullWaitGameRunnable.getInstance())
            ElseIf J2MEUtil.isHTML() Then
                PreLogUtil.put(JR.toString(stringMaker_.append(commonSeps_.f_SPACE).append(GraphicsStrings.getInstance().f_HTML).append(commonSeps_.f_SPACE).append(Me.f_RUNNABLE_u8).append(Me.f_stringUtil.toString(Me.f_runnable_u0))), Me, Me.f_commonStrings.f_UPDATE)
                Me.setUsedRunnable(Me.f_runnable_u0)
            ElseIf ((TypeOf Me.f_openGlReadydisplayable Is DemoCanvas) OrElse (TypeOf Me.f_openGlReadydisplayable Is AllBinaryGameCanvas)) OrElse features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
                PreLogUtil.put(JR.toString(stringMaker_.append(commonSeps_.f_SPACE).append(JR.toString(OpenGLFeatureFactory.getInstance().f_OPENGL)).append(commonSeps_.f_SPACE).append(Me.f_RUNNABLE_u8).append(Me.f_stringUtil.toString(Me.f_runnable_u0))), Me, Me.f_commonStrings.f_UPDATE)
                Me.setUsedRunnable(Me.f_runnable_u0)
            Else
                PreLogUtil.put(JR.toString(stringMaker_.append(Me.f_RUNNABLE_u8).append(Me.f_stringUtil.toString(NullRunnable.getInstance()))), Me, Me.f_commonStrings.f_UPDATE)
                Me.setUsedRunnable(NullWaitGameRunnable.getInstance())
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function getDisplayable() As Displayable
        Return Me.f_displayable
        End Function
    

        Public Overridable Overloads Function getUsedRunnable() As GameRunnable
        Return Me.f_usedRunnable
        End Function
    

        Public Overridable Overloads Sub setUsedRunnable(ByVal usedRunnable As GameRunnable)
        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_RUNNABLE_u8).append(Me.f_stringUtil.toString(Me.f_runnable_u0)).append(CommonSeps.getInstance().f_COLON_SEP).append(Me.f_stringUtil.toString(usedRunnable))), Me, Me.f_SET_USED_RUNNABLE)
        Me.f_usedRunnable = usedRunnable
        End Sub
    End Class

End Namespace

