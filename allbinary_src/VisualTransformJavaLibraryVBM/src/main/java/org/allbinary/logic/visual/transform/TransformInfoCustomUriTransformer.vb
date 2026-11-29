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

    Public Class TransformInfoCustomUriTransformer
        Inherits BasicTransformer
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface As TransformInfoInterface)
            MyBase.New(abeClientInformation, transformInfoInterface)
        
        Dim transformInfoObjectConfigInterface As TransformInfoObjectConfigInterface = CType(TransformInfoObjectConfigAndManipulatorFactory.getInstance().getInstance(abeClientInformation, transformInfoInterface), TransformInfoObjectConfigInterface)
        Me.setURIResolver(CType(New CustomUriResolver(transformInfoObjectConfigInterface.getImportUriPath(), CType(Me.getURIResolver(), BasicUriResolver)), URIResolver))
        End Sub
    End Class

End Namespace

