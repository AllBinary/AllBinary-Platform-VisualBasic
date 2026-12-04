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

    Public Class GeographicMapCellType
        Public f_logUtil As LogUtil
        Public f_type As Integer
        Public Shared f_NULL_GEOGRAPHIC_MAP_CELL_TYPE_ARRAY As GeographicMapCellType()
        Public Shared f_NULL_GEOGRAPHIC_MAP_CELL_TYPE As GeographicMapCellType

        Shared Sub New()
            GeographicMapCellType.f_NULL_GEOGRAPHIC_MAP_CELL_TYPE_ARRAY = New GeographicMapCellType((0) - 1) {}
            GeographicMapCellType.f_NULL_GEOGRAPHIC_MAP_CELL_TYPE = New GeographicMapCellType(JInteger.f_MIN_VALUE, 0)
        End Sub

        Private Sub jfields_GeographicMapCellType()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal type As Integer, ByVal reset As Integer)
            Me.jfields_GeographicMapCellType()
        Me.f_type = type
        If type <> JInteger.f_MIN_VALUE Then
            Dim geographicMapCellTypeFactory_ As GeographicMapCellTypeFactory = GeographicMapCellTypeFactory.getInstance()
            Dim geographicMapCellTypeArray As GeographicMapCellType() = geographicMapCellTypeFactory_.getGeographicMapCellTypeArray()
            If (geographicMapCellTypeArray(type) Is Nothing) OrElse (reset = 1) Then
                geographicMapCellTypeArray(type) = Me
            Else
                If reset <> (-1) Then
                    Throw JR.toThrow(New JRuntimeException())
                End If
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function [getType]() As Integer
        Return Me.f_type
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(SmallIntegerSingletonFactory.getInstance().getAt(Me.f_type))
        End Function
    End Class

End Namespace

