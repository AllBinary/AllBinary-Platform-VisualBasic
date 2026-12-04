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

    Public Class TestInputAutomationCaptureWorker
        Inherits AbstractInputAutomationWorker
        Public f_logUtil As LogUtil
        Public f_genericProfileActions As GenericProfileActions
        Public f_MESSAGE As String
        Public f_PROCESS_DATA_WORKER_RESULTS As String
        Public f_IMAGE_AVAILABLE_SO_PROCESSING As String
        Public f_IMAGE_NOT_AVAILABLE As String

        Private Sub jfields_TestInputAutomationCaptureWorker()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_MESSAGE = "GenericInputAutomationCaptureWorker"
            Me.f_PROCESS_DATA_WORKER_RESULTS = "processDataWorkerResults"
            Me.f_IMAGE_AVAILABLE_SO_PROCESSING = "Image Available so processing"
            Me.f_IMAGE_NOT_AVAILABLE = "Image Not Available"
        End Sub
    

        Public Sub New(ByVal inputAutomationActionInterface_ As InputAutomationActionInterface, ByVal genericProfileActions_ As GenericProfileActions, ByVal imageComparatorConstraintsInterface_ As ImageComparatorConstraintsInterface, ByVal motionRectangleConstraintsInterface_ As MotionRectangleConstraintsInterface)
            MyBase.New(inputAutomationActionInterface_)
            Me.jfields_TestInputAutomationCaptureWorker()
        
        Me.f_logUtil.putF(Me.f_MESSAGE, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.setGenericProfileActions(genericProfileActions_)
        End Sub
    

        Public Overridable Overloads Sub processDataWorkerResults()
        Dim cacheInterface_ As J2SECacheInterface = CType(CapturedBufferedImagesCacheSingleton.getInstance(), J2SECacheInterface)
        If cacheInterface_.keySet().size() > 0 Then
            Me.f_logUtil.putF(Me.f_IMAGE_AVAILABLE_SO_PROCESSING, Me, Me.f_PROCESS_DATA_WORKER_RESULTS)
            Dim anyType As Object = cacheInterface_.keySet().toArray()(0)
            Dim hashMap As HashMap = Me.getGenericProfileActions().getHashMap()
            Dim [set] As [Set] = hashMap.keySet()
            Dim actionNameArray As Object() = [set].toArray()
            Dim size As Integer = actionNameArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim actionNameString As String = CType(actionNameArray(index), String)
                Dim genericProfileAction_ As GenericProfileAction = CType(hashMap.[get](actionNameString), GenericProfileAction)
                Dim genericProfileActionScript_ As GenericProfileActionScript = genericProfileAction_.getGenericProfileActionScript()
                Dim vector As BasicArrayList = genericProfileActionScript_.getProfileActionConditionInterfaceVector()
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            cacheInterface_.[get](anyType)
        Else
            Me.f_logUtil.putF(Me.f_IMAGE_NOT_AVAILABLE, Me, Me.f_PROCESS_DATA_WORKER_RESULTS)
        End If
        End Sub
    

        Public Overloads Overrides Sub process()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_PROCESS)
        Me.startDataWorkers()
        Me.processDataWorkerResults()
        End Sub
    

        Public Overridable Overloads Function getGenericProfileActions() As GenericProfileActions
        Return Me.f_genericProfileActions
        End Function
    

        Public Overridable Overloads Sub setGenericProfileActions(ByVal genericProfileActions_ As GenericProfileActions)
        Me.f_genericProfileActions = genericProfileActions_
        End Sub
    End Class

End Namespace

