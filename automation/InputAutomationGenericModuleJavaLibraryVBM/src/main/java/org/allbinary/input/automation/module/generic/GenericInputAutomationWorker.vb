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

    Public Class GenericInputAutomationWorker
        Inherits AbstractInputAutomationWorker
        Public f_logUtil As LogUtil
        Public f_PROCESS_DATA_WORKER_RESULTS As String
        Public f_lastFrame As Object
        Public f_frame As Object
        Public f_genericProfile As GenericProfile

        Private Sub jfields_GenericInputAutomationWorker()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_PROCESS_DATA_WORKER_RESULTS = "processDataWorkerResults"
            Me.f_lastFrame = JR.boxLong(-1)
        End Sub
    

        Public Sub New(ByVal inputAutomationActionInterface_ As InputAutomationActionInterface, ByVal genericProfile_ As GenericProfile, ByVal motionRectangleConstraintsInterface_ As MotionRectangleConstraintsInterface, ByVal imageComparatorConstraintsInterface_ As ImageComparatorConstraintsInterface)
            MyBase.New(inputAutomationActionInterface_)
            Me.jfields_GenericInputAutomationWorker()
        
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.setCaptureWorker(GenericProfileCaptureWorkerFactory.getInstance(genericProfile_))
        Me.setInputAutomationActionInterface(inputAutomationActionInterface_)
        Me.setImageComparisonWorker(New ImageComparisonWorker(imageComparatorConstraintsInterface_))
        Me.setMotionRectanglesWorker(New MotionRectanglesWorker(motionRectangleConstraintsInterface_))
        Me.setGenericProfile(genericProfile_)
        Dim vector As BasicArrayList = Me.getGenericProfile().getGenericProfileDataWorkerTypeVector()
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim genericProfileDataWorkerType_ As GenericProfileDataWorkerType = CType(vector.[get](index), GenericProfileDataWorkerType)
            Me.f_logUtil.putF("Adding Listener: " & JR.str(genericProfileDataWorkerType_), Me, Me.f_commonStrings.f_CONSTRUCTOR)
            If JR.same(genericProfileDataWorkerType_, GenericProfileDataWorkerType.f_COMPARISON) Then
                Me.getCaptureWorker().addListenerInterface(Me.getImageComparisonWorker())
            ElseIf JR.same(genericProfileDataWorkerType_, GenericProfileDataWorkerType.f_MOTION) Then
                Me.getImageComparisonWorker().addListenerInterface(Me.getMotionRectanglesWorker())
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub processDataWorkerResults()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_PROCESS_DATA_WORKER_RESULTS)
        Me.waitForDataWorkers()
        Dim cacheInterface_ As J2SECacheInterface = CType(CapturedBufferedImagesCacheSingleton.getInstance(), J2SECacheInterface)
        Dim keyArray As Object() = cacheInterface_.keySet().toArray()
        If keyArray.Length > 0 Then
            Me.f_logUtil.putF("Image Available", Me, Me.f_PROCESS_DATA_WORKER_RESULTS)
            Me.setFrame(CObj(keyArray(keyArray.Length - 1)))
            If Me.getFrame() > Me.f_lastFrame Then
                Me.f_logUtil.putF("Processing new frame: " & JR.str(Me.getFrame()), Me, Me.f_PROCESS_DATA_WORKER_RESULTS)
                Dim hashMap As HashMap = Me.getGenericProfile().getGenericProfileActions().getHashMap()
                Dim [set] As [Set] = hashMap.keySet()
                Me.f_logUtil.putF("Processing " & JR.str([set].size()) & "Actions", Me, Me.f_PROCESS_DATA_WORKER_RESULTS)
                Dim actionNameArray As Object() = [set].toArray()
                Dim size As Integer = actionNameArray.Length
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim actionNameString As String = CType(actionNameArray(index), String)
                    Me.f_logUtil.putF("Processing Action: " & JR.str(actionNameString), Me, Me.f_PROCESS_DATA_WORKER_RESULTS)
                    Dim genericProfileAction_ As GenericProfileAction = CType(hashMap.[get](actionNameString), GenericProfileAction)
                    Dim genericProfileActionScript_ As GenericProfileActionScript = genericProfileAction_.getGenericProfileActionScript()
                    Dim vector As BasicArrayList = genericProfileActionScript_.getProfileActionConditionInterfaceVector()
                    CaptureWorkerUtil.processProfileActionConditions(vector, Me.getFrame())
                jcontinue2:
                    index += 1
                Loop
                End If
                jbreak2:
                Me.f_lastFrame = Me.getFrame()
            End If
        Else
            Me.f_logUtil.putF("Image Not Available", Me, Me.f_PROCESS_DATA_WORKER_RESULTS)
        End If
        End Sub
    

        Public Overloads Overrides Sub process()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_PROCESS)
        Me.startDataWorkers()
        Me.processDataWorkerResults()
        End Sub
    

        Public Overridable Overloads Function getGenericProfile() As GenericProfile
        Return Me.f_genericProfile
        End Function
    

        Public Overridable Overloads Sub setGenericProfile(ByVal genericProfile_ As GenericProfile)
        Me.f_genericProfile = genericProfile_
        End Sub
    

        Public Overridable Overloads Function getFrame() As Object
        Return Me.f_frame
        End Function
    

        Public Overridable Overloads Sub setFrame(ByVal frame As Object)
        Me.f_frame = frame
        End Sub
    End Class

End Namespace

