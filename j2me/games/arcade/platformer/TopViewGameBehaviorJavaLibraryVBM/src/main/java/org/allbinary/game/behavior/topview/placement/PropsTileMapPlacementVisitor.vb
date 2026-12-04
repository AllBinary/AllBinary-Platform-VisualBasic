' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class PropsTileMapPlacementVisitor
        Inherits TileMapPlacementVisitor
        Public f_logUtil As LogUtil
        Public f_randomFactory As MyRandomFactory

        Public Sub New()
            Me.jfields_PropsTileMapPlacementVisitor()
        End Sub

        Private Sub jfields_PropsTileMapPlacementVisitor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_randomFactory = MyRandomFactory.getInstance()
        End Sub
    

        Public Overloads Overrides Sub visit(ByVal lastMap As TiledMap, ByVal mapData_ As Integer()())
        Dim layerIndex As Integer = 0
        Dim tileLayer_ As TileLayer = (CType(lastMap.getLayer(layerIndex), TileLayer))
        Dim mapArray As Integer()() = tileLayer_.getMapArray()
        Dim size As Integer = mapData_.Length
        Dim size2 As Integer = mapData_(0).Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < size2
                If mapArray(index)(index2) = 14 Then
                Else
                    Me.visit2(mapArray, mapData_, index, index2)
                End If
                If (index Mod 7) = 0 Then
                    If mapArray(index)(index2) = 19 Then
                        Dim randomInt As Integer = Me.f_randomFactory.getAbsoluteNextIntAllowZero(3)
                        If randomInt = 0 Then
                            mapData_(index)(index2) = 1
                        ElseIf randomInt = 1 Then
                            mapData_(index)(index2) = 81
                        ElseIf randomInt = 2 Then
                            mapData_(index)(index2) = 97
                        End If
                    ElseIf mapArray(index)(index2) = 17 Then
                        Dim randomInt As Integer = Me.f_randomFactory.getAbsoluteNextIntAllowZero(3)
                        If randomInt = 0 Then
                            mapData_(index)(index2) = 17
                        ElseIf randomInt = 1 Then
                            mapData_(index)(index2) = 81
                        ElseIf randomInt = 2 Then
                            mapData_(index)(index2) = 97
                        End If
                    End If
                End If
                If (index2 Mod 7) = 0 Then
                    If mapArray(index)(index2) = 34 Then
                        Dim randomInt As Integer = Me.f_randomFactory.getAbsoluteNextIntAllowZero(4)
                        If randomInt = 0 Then
                            mapData_(index)(index2) = 33
                        ElseIf randomInt = 1 Then
                            mapData_(index)(index2) = 65
                        ElseIf randomInt = 2 Then
                            mapData_(index)(index2) = 81
                        ElseIf randomInt = 3 Then
                            mapData_(index)(index2) = 97
                        End If
                    End If
                End If
            jcontinue2:
                index2 += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub visit2(ByVal mapArray As Integer()(), ByVal mapData_ As Integer()(), ByVal index As Integer, ByVal index2 As Integer)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim countX As Integer = 0
        Dim countY As Integer = 0
        Dim index3 As Integer = index - 1
        If True Then
        Dim index4 As Integer = index2 - 1
        Do While index4 > 0
            index3 -= 1
            If (index3 < 0) OrElse (index4 < 0) Then
                Return
            End If
            If (mapArray(index3)(index4) <> 14) OrElse (mapData_(index3)(index4) <> 0) Then
                If (countX > 10) AndAlso (countY > 10) Then
                    If True Then
                    Dim index5 As Integer = index3 + 1
                    Do While index5 < (index - 1)
                        If True Then
                        Dim index6 As Integer = index4 + 1
                        Do While index6 < (index2 - 1)
                            If (mapArray(index5)(index6) <> 14) OrElse (mapData_(index5)(index6) <> 0) Then
                                Return
                            End If
                        jcontinue5:
                            index6 += 1
                        Loop
                        End If
                        jbreak5:
                    jcontinue4:
                        index5 += 1
                    Loop
                    End If
                    jbreak4:
                    Dim x As Integer = index - (countX \ 2)
                    Dim y As Integer = index2 - (countY \ 2)
                    If (((x >= 0) AndAlso (y >= 0)) AndAlso (x < mapData_.Length)) AndAlso (y < mapData_(0).Length) Then
                    End If
                End If
                Return
            End If
            countY += 1
            countX += 1
        jcontinue3:
            index4 -= 1
        Loop
        End If
        jbreak3:
        End Sub
    End Class

End Namespace

