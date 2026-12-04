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

    Public Class ResolveCompleteMotionGestureListener
        Implements CompleteMotionGestureListenerInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_ResolveCompleteMotionGestureListener()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ResolveCompleteMotionGestureListener()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF("MotionGesture to CompleteMotionGesture Reciever", Me, commonStrings_.f_CONSTRUCTOR)
        CompleteMotionGestureInputEventHandler.getInstance().addListener(New GameKeyFromMotionGestureEventListener())
        End Sub
    

        Public Overridable Overloads Sub onMotionGestureCompleted(ByVal list As BasicArrayList)
        Dim configuration As MotionGestureConfiguration = MotionGestureConfigurationFactory.getInstance()
        Dim commandActionsList As BasicArrayList = configuration.getAssociateCommandActionsList()
        Dim size As Integer = commandActionsList.size()
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            Dim association As MotionGestureToMotionGestureActionAssociation = CType(commandActionsList.f_objectArray(index), MotionGestureToMotionGestureActionAssociation)
            If association.isMotionGestureArrayEquals(list) = True Then
                Dim completeMotionGestureInputEvent_ As GameKeyCompleteMotionGestureInputEvent = CType(association.getCommandAction(), GameKeyCompleteMotionGestureInputEvent)
                CompleteMotionGestureInputEventHandler.getInstance().fireEvent(completeMotionGestureInputEvent_)
                GoTo jbreak1
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub

        Private Sub jimpl_CompleteMotionGestureListenerInterface_onMotionGestureCompleted_1(ByVal jp0 As BasicArrayList) Implements CompleteMotionGestureListenerInterface.onMotionGestureCompleted
            Me.onMotionGestureCompleted(jp0)
        End Sub
    End Class

End Namespace

