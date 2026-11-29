' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Interface RTSInterface
        Overloads Function isSelfUpgradeable() As Boolean
        Overloads Function isCompleted() As Boolean
        Overloads Function getPercentComplete() As Integer
        Overloads Function getLevel() As Integer
        Overloads Function getMaxLevel() As Integer
        Overloads Function getCost() As Integer
        Overloads Sub downgrade()
        Overloads Function getDowngradeCost() As Integer
        Overloads Function isDowngradeable() As Boolean
        Overloads Function getUpgradeCost() As Integer
        Overloads Function isUpgradeable() As Boolean
        Overloads Sub upgrade()
    End Interface

End Namespace

