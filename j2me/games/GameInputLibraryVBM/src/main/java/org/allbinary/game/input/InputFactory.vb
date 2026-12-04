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

    Public Class InputFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_KEY_CODE_LABEL As String
        Public f_DEVICE_ID_LABEL As String
        Public f_MAX As Integer
        Public f_inputIntegerArray As Input()
        Public f_NO_INPUT As Input
        Public Shared f_instance As Object

        Shared Sub New()
            InputFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_InputFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_KEY_CODE_LABEL = "KeyCode: "
            Me.f_DEVICE_ID_LABEL = "DeviceId: "
            Me.f_MAX = SmallIntegerSingletonFactory.getInstance().getMin()
            Me.f_inputIntegerArray = New Input((Me.f_MAX) - 1) {}
            Me.f_NO_INPUT = New Input(0, Me.f_commonStrings.f_UNKNOWN)
        End Sub
    

        Public Shared Overloads Function getInstance() As InputFactory
        If JR.same(InputFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            InputFactory.f_instance = New InputFactory()
        End If
        Return CType(InputFactory.f_instance, InputFactory)
        End Function
    

        Public Sub New()
            Me.jfields_InputFactory()
        Dim size As Integer = Me.f_inputIntegerArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_inputIntegerArray(index) = Me.f_NO_INPUT
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub add(ByVal id_ As Integer, ByVal input_ As Input)
        Me.f_inputIntegerArray(id_) = input_
        End Sub
    

        Public Overridable Overloads Function getInstanceById(ByVal id_ As Integer) As Input
        If id_ < 0 Then
            id_ = -(id_)
        End If
        If id_ > Me.f_inputIntegerArray.Length Then
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Warning id: ").appendint(id_)), Me, Me.f_commonStrings.f_GET_INSTANCE)
            Return Me.f_NO_INPUT
        End If
        Return Me.f_inputIntegerArray(id_)
        End Function
    End Class

End Namespace

