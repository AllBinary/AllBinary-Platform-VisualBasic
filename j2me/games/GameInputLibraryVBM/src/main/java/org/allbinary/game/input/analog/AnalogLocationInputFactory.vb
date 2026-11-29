' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class AnalogLocationInputFactory
        Public f_list As BasicArrayList
        Public Shared f_instance As AnalogLocationInputFactory

        Shared Sub New()
            AnalogLocationInputFactory.f_instance = New AnalogLocationInputFactory()
        End Sub

        Private Sub jfields_AnalogLocationInputFactory()
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As AnalogLocationInputFactory
        Return AnalogLocationInputFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AnalogLocationInputFactory()
        End Sub
    

        Public Overridable Overloads Sub addPlayer(ByVal playerInputId As Integer)
        Dim analogLocationInput As AnalogLocationInput = AnalogLocationInput.f_NULL_ANALOG_LOCATION_INPUT
        If playerInputId < Me.f_list.size() Then
            analogLocationInput = CType(Me.f_list.[get](playerInputId), AnalogLocationInput)
        End If
        If JR.same(analogLocationInput, AnalogLocationInput.f_NULL_ANALOG_LOCATION_INPUT) Then
            analogLocationInput = New AnalogLocationInput(playerInputId)
            Me.f_list.add(analogLocationInput)
        End If
        End Sub
    

        Public Overridable Overloads Function getInstanceForPlayer(ByVal playerInputId As Integer) As AnalogLocationInput
        Return CType(Me.f_list.[get](playerInputId), AnalogLocationInput)
        End Function
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_list
        End Function
    End Class

End Namespace

