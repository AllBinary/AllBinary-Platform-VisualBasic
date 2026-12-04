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

    Public Class PlatformInputMappingFactory
        Public f_logUtil As LogUtil
        Public f_inputToGameKeyMapping As PersistentInputMapping
        Public Shared f_instance As PlatformInputMappingFactory

        Shared Sub New()
            PlatformInputMappingFactory.f_instance = New PlatformInputMappingFactory()
        End Sub

        Public Sub New()
            Me.jfields_PlatformInputMappingFactory()
        End Sub

        Private Sub jfields_PlatformInputMappingFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_inputToGameKeyMapping = PersistentInputMapping.getNullInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As PlatformInputMappingFactory
        Return PlatformInputMappingFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getPersistentInputMappingInstance() As PersistentInputMapping
        Try
            If JR.same(Me.f_inputToGameKeyMapping, PersistentInputMapping.getNullInstance()) Then
                Me.f_inputToGameKeyMapping = New MotionLaptopGameInputMapping()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            Else
                Throw
            End If
        End Try
        Return Me.f_inputToGameKeyMapping
        End Function
    End Class

End Namespace

