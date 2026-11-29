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

    Public Interface WorkAreaJPanelInterface
        Inherits KeyListener
        Overloads Function getName() As String
        Overloads Sub deselect()
        Overloads Sub [select]()
        Overloads Sub changeZoom(ByVal factor As Integer)
        Overloads Sub explodeAll()
        Overloads Sub autoRotate(ByVal increments As Integer, ByVal totalAngle As Integer)
        Overloads Sub autoExplode(ByVal numberOfFrames As Integer, ByVal explodeType As Integer)
        Overloads Sub autoMirror()
        Overloads Sub play()
        Overloads Sub [stop]()
        Overloads Function isPlaying() As Boolean
        Overloads Function toDocument() As Document
    End Interface

End Namespace

