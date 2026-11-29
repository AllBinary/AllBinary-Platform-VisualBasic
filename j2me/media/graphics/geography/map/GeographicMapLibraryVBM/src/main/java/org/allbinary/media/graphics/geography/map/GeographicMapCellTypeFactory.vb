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

    Public Class GeographicMapCellTypeFactory
        Public f_logUtil As LogUtil
        Public f_geographicMapCellTypeArray As GeographicMapCellType()
        Public Shared f_instance As GeographicMapCellTypeFactory

        Shared Sub New()
            GeographicMapCellTypeFactory.f_instance = New GeographicMapCellTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_GeographicMapCellTypeFactory()
        End Sub

        Private Sub jfields_GeographicMapCellTypeFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_geographicMapCellTypeArray = New GeographicMapCellType((512) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstance() As GeographicMapCellTypeFactory
        Return GeographicMapCellTypeFactory.f_instance
        End Function
    

        Public Overridable Overloads Function [get](ByVal type As Integer) As GeographicMapCellType
        Return Me.f_geographicMapCellTypeArray(type)
        End Function
    

        Public Overridable Overloads Function getGeographicMapCellTypeArray() As GeographicMapCellType()
        Return Me.f_geographicMapCellTypeArray
        End Function
    

        Public Overridable Overloads Function getStartType() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getEndType() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getEmptyType() As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function isPath(ByVal cellType As GeographicMapCellType) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

