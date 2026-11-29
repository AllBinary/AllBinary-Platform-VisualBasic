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

    Public Class TransformInfoHttpStoreNoManipulation
        Inherits TransformInfoHttpStore
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(propertiesHashMap, pageContext)
        
        End Sub
    

        Public Overloads Overrides Sub setObjectConfigFile(ByVal value As String)
        Me.setObjectConfigFileName(value)
        Me.setObjectConfigInterface(TransformInfoObjectConfigNoManipulationFactory.getInstance().getInstance(Me, Me.getObjectConfigFilePath()))
        End Sub
    

        Public Overloads Overrides Sub setObjectConfig(ByVal value As String)
        Throw JR.toThrow(New JException("Should not set from config"))
        End Sub
    End Class

End Namespace

