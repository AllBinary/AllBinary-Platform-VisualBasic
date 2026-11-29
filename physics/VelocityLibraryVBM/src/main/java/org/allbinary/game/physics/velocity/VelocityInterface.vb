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

    Public Interface VelocityInterface
        Inherits BasicVelocityInterface
        Overloads Function getMaxForwardVelocity() As Integer
        Overloads Function getMaxReverseVelocity() As Integer
        Overloads Sub limitMaxXYForwardVelocity()
        Overloads Sub limitMaxXYReverseVelocity()
        Overloads Sub limitXYToForwardAndReverseMaxVelocity()
        Overloads Sub limitMaxXYVelocity(ByVal maxVelocity As Integer)
        Overloads Sub setMaxForwardVelocity(ByVal maxForwardVelocity As Integer)
        Overloads Sub setMaxReverseVelocity(ByVal maxReverseVelocity As Integer)
    End Interface

End Namespace

