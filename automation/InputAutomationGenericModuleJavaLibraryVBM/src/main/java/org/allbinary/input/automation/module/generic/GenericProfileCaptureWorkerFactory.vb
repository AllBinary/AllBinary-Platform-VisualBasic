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

    Public Class GenericProfileCaptureWorkerFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal genericProfile_ As GenericProfile) As CaptureWorkerInterface
        Dim vector As BasicArrayList = genericProfile_.getGenericProfileDataWorkerTypeVector()
        Dim size As Integer = vector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim genericProfileDataWorkerType_ As GenericProfileDataWorkerType = CType(vector.[get](index), GenericProfileDataWorkerType)
            If JR.same(genericProfileDataWorkerType_, GenericProfileDataWorkerType.f_SCREEN_CAPTURE) Then
                Return New ScreenCaptureImagesWorker()
            ElseIf JR.same(genericProfileDataWorkerType_, GenericProfileDataWorkerType.f_SAVED_CAPTURE) Then
                Return New SavedCaptureImagesWorker(CType(genericProfileDataWorkerType_, SavedCaptureGenericProfileDataWorkerType))
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Throw JR.toThrow(New JException("No CaptureWorkerInterface specified in GenericProfile"))
        End Function
    End Class

End Namespace

