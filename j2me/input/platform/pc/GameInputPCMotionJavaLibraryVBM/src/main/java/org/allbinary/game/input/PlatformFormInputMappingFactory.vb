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

    Public Class PlatformFormInputMappingFactory
        Public f_logUtil As LogUtil
        Public f_inputToGameKeyMapping As InputToGameKeyMapping
        Public Shared f_instance As Object

        Shared Sub New()
            PlatformFormInputMappingFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
            Me.jfields_PlatformFormInputMappingFactory()
        End Sub

        Private Sub jfields_PlatformFormInputMappingFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_inputToGameKeyMapping = InputToGameKeyMapping.getNullInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As PlatformFormInputMappingFactory
        If JR.same(PlatformFormInputMappingFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            PlatformFormInputMappingFactory.f_instance = New PlatformFormInputMappingFactory()
        End If
        Return CType(PlatformFormInputMappingFactory.f_instance, PlatformFormInputMappingFactory)
        End Function
    

        Public Overridable Overloads Function getOrCreate() As InputToGameKeyMapping
        Try
            If JR.same(Me.f_inputToGameKeyMapping, InputToGameKeyMapping.getNullInstance()) Then
                Dim pcKeyFactory As PCKeyFactory = PCKeyFactory.getInstance()
                Dim inputToGameKeyMapping As InputToGameKeyMapping = New InputToGameKeyMapping()
                Dim gameKeyFactory As GameKeyFactory = GameKeyFactory.getInstance()
                Dim basicTouchInputFactory As BasicTouchInputFactory = BasicTouchInputFactory.getInstance()
                inputToGameKeyMapping.add(gameKeyFactory.f_UP, pcKeyFactory.f_DPAD_UP)
                inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, pcKeyFactory.f_DPAD_DOWN)
                inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, pcKeyFactory.f_DPAD_LEFT)
                inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, pcKeyFactory.f_DPAD_RIGHT)
                inputToGameKeyMapping.add(gameKeyFactory.f_KEY_NUM1, pcKeyFactory.f_ENTER)
                inputToGameKeyMapping.add(gameKeyFactory.f_UP, basicTouchInputFactory.f_UP)
                inputToGameKeyMapping.add(gameKeyFactory.f_LEFT, basicTouchInputFactory.f_LEFT)
                inputToGameKeyMapping.add(gameKeyFactory.f_RIGHT, basicTouchInputFactory.f_RIGHT)
                inputToGameKeyMapping.add(gameKeyFactory.f_DOWN, basicTouchInputFactory.f_DOWN)
                Me.f_inputToGameKeyMapping = inputToGameKeyMapping
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, commonStrings.f_GET_INSTANCE, e)
            Else
                Throw
            End If
        End Try
        Return Me.f_inputToGameKeyMapping
        End Function
    End Class

End Namespace

