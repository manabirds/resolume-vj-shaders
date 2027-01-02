/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hypnotic optical illusion ripples distort parallel geometric lines through a shifting spherical lens field, generating dizzying depth effects across the display.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    
    float t = TIME * uSpeed + phase * 6.2831853;
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    // Spherical bulge lens distortion
    float bulgeFactor = 1.0 + uBulge * (1.0 - smoothstep(0.0, 0.8, r)) * (1.0 + aLow * 0.5);
    vec2 distortedUV = uv * bulgeFactor;
    
    float wave = sin(distortedUV.x * uArcFreq + t) * cos(distortedUV.y * uArcFreq - t);
    float pattern = abs(sin(length(distortedUV) * uArcFreq * 1.5 - t * 2.0 + wave));
    pattern = smoothstep(0.4, 0.5, pattern);
    
    vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(0.9, 0.2, 1.0), 0.5 + 0.5 * sin(distortedUV.x * 4.0 + t));
    col *= pattern * uGlow;
    
    // Center safe dimming
    col *= smoothstep(uCenterDim - 0.1, uCenterDim + 0.1, r);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
