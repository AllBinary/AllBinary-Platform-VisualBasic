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

    Public Class BasicTopViewGeographicMapCellType
        Public f_logUtil As LogUtil
        Public f_name As String
        Public f_cost As Integer
        Public f_types As Integer()

        Private Sub jfields_BasicTopViewGeographicMapCellType()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function createType(ByVal name As String, ByVal type As Integer, ByVal cost As Integer) As BasicTopViewGeographicMapCellType
        Dim types As BasicArrayList = New BasicArrayListS(1)
        types.add(type)
        Return New BasicTopViewGeographicMapCellType(name, types, cost)
        End Function
    

        Public Sub New(ByVal name As String, ByVal types As BasicArrayList, ByVal cost As Integer)
            Me.jfields_BasicTopViewGeographicMapCellType()
        Dim size As Integer = types.size()
        Dim typeArray As Integer() = New Integer((size) - 1) {}
        Dim typeAsInteger As Object = Nothing
        Dim type As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < size
            typeAsInteger = (CObj(types.[get](index)))
            type = JR.intValue(typeAsInteger)
            If GeographicMapCellTypeFactory.getInstance().getGeographicMapCellTypeArray()(type) Is Nothing Then
                JR.ignore(New RaceTrackGeographicMapCellType(name, type, cost, 0))
            Else
            End If
            typeArray(index) = type
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_name = name
        Me.f_cost = cost
        Me.f_types = typeArray
        End Sub
    

        Public Overridable Overloads Function isType(ByVal type As GeographicMapCellType) As Boolean
        Return Me.hasType(type.[getType]())
        End Function
    

        Public Overridable Overloads Function hasType(ByVal type As Integer) As Boolean
        Dim size As Integer = Me.f_types.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If Me.f_types(index) = type Then
                Return True
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return False
        End Function
    

        Public Overridable Overloads Function getTypes() As Integer()
        Return Me.f_types
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim size As Integer = Me.f_types.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            stringMaker_.appendint(Me.f_types(index)).append(CommonSeps.getInstance().f_COMMA)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return JR.toString(stringMaker_)
        End Function
    End Class

End Namespace

