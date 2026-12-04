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

    Public Class CompoundTransform
        Inherits AbTransformer
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface

        Private Sub jfields_CompoundTransform()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_CompoundTransform()
        
        Me.setURIResolver(CType(New StoreUriResolver(Me.getTransformInfoInterface(), CType(Me.getURIResolver(), BasicUriResolver)), URIResolver))
        Dim objectConfig As CompoundContextTransformInfoObjectConfig = New CompoundContextTransformInfoObjectConfig(Me.f_abeClientInformation, Me.getTransformInfoInterface(), Me.getTransformInfoInterface().getObjectConfigInterface().toXmlDoc())
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF(JR.str(("" & ChrW(10) & "ObjectConfig: " & ChrW(10) & "")) & JR.str(JR.toString(objectConfig)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Dim templateInputStream As InputStream = objectConfig.createInputStream()
        Me.setInputStream(templateInputStream)
        End Sub
    End Class

End Namespace

