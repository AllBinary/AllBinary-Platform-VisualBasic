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

    Public Class FullScreenUtil
        Public Shared f_instance As FullScreenUtil

        Shared Sub New()
            FullScreenUtil.f_instance = New FullScreenUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As FullScreenUtil
        Return FullScreenUtil.f_instance
        End Function
    

        Public Overloads Sub initOnRun(ByVal fullScreenInterface As Canvas, ByVal commandListener_ As CommandListener)
        Call (CType(fullScreenInterface, RunnableCanvas)).waitOnNotify(0)
        If commandListener_ IsNot Nothing Then
            Me.init(fullScreenInterface)
        End If
        End Sub
    

        Public Overloads Sub init(ByVal fullScreenInterface As Canvas)
        Dim mainFeatureFactory_ As MainFeatureFactory = MainFeatureFactory.getInstance()
        Dim features_ As Features = Features.getInstance()
        If features_.isFeature(mainFeatureFactory_.f_FULL_SCREEN) Then
            fullScreenInterface.setFullScreenMode(True)
        Else
            fullScreenInterface.setFullScreenMode(False)
        End If
        End Sub
    

        Public Overloads Function isScreenChange(ByVal isFullScreen As Boolean) As Boolean
        Dim mainFeatureFactory_ As MainFeatureFactory = MainFeatureFactory.getInstance()
        Dim features_ As Features = Features.getInstance()
        If features_.isFeature(mainFeatureFactory_.f_FULL_SCREEN) <> isFullScreen Then
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Function isScreenChangeCanvas(ByVal fullScreenInterface As Canvas) As Boolean
        Return Me.isScreenChange(fullScreenInterface.isFullScreenMode())
        End Function
    End Class

End Namespace

