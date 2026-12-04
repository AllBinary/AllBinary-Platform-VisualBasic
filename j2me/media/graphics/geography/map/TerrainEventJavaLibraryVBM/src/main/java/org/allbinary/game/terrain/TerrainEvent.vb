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

    Public Class TerrainEvent
        Inherits AllBinaryEventObject
        Public f_basicTerrainInfo As BasicTerrainInfo

        Private Sub jfields_TerrainEvent()
            Me.f_basicTerrainInfo = BasicTerrainInfo.f_NULL_BASIC_TERRAIN_INFO
        End Sub
    

        Public Sub New(ByVal basicTerrainInfo_ As Object)
            MyBase.New(basicTerrainInfo_)
            Me.jfields_TerrainEvent()
        
        Me.setBasicTerrainInfo(Me.f_basicTerrainInfo)
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("TerrainEvent: " & ChrW(10) & ""))
        stringBuffer.append("LayerInterface: ")
        stringBuffer.append(JR.toString(Me.f_basicTerrainInfo))
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getBasicTerrainInfo() As BasicTerrainInfo
        Return Me.f_basicTerrainInfo
        End Function
    

        Public Overridable Overloads Sub setBasicTerrainInfo(ByVal basicTerrainInfo_ As BasicTerrainInfo)
        Me.f_basicTerrainInfo = basicTerrainInfo_
        End Sub
    

        Public Overridable Overloads Sub setBasicTerrainInfoForCircularStaticPool(ByVal basicTerrainInfo_ As BasicTerrainInfo)
        Me.f_basicTerrainInfo = basicTerrainInfo_
        End Sub
    End Class

End Namespace

