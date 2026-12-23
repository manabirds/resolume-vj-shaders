/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Precision geometric optical iris shutter [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 1.0 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 48.0, "MIN": 12.0, "MAX": 96.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float angleOffset = loopProgress * 6.2831853;
    float kick = shapeAudio(uAudioLow) * 0.15;
    float openRadius = max(uOpenAmount, 0.35) + kick;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x) + angleOffset;
    
    float bladeAngle = 6.2831853 / max(floor(uBlades), 3.0);
    float sector = mod(theta, bladeAngle) - 0.5 * bladeAngle;
    
    vec2 bUV = vec2(r * cos(sector), r * sin(sector));
    float bladeEdge = abs(bUV.y - (bUV.x - openRadius) * 0.65);
    float edgeW = max(fwidth(bladeEdge), 1e-4);
    float bladeLine = smoothstep(edgeW * 1.5, 0.0, bladeEdge);
    float bladeGlow = exp(-bladeEdge * (18.0 / uGlow)) * 0.7;
    
    float outerRing = abs(r - (openRadius + 0.38));
    float ringLine = smoothstep(max(fwidth(outerRing), 1e-4) * 1.5, 0.0, outerRing);
    
    float ticks = cos(theta * uTickDensity);
    float tickMask = smoothstep(0.85, 0.98, ticks) * smoothstep(0.015, 0.0, abs(r - (openRadius + 0.32)));
    
    vec3 colIce = vec3(0.3, 0.75, 1.0);
    vec3 colSapphire = vec3(0.05, 0.25, 0.8);
    vec3 colWhite = vec3(0.95, 0.98, 1.0);
    
    vec3 col = colIce * (bladeLine * 1.4 + bladeGlow);
    col += colWhite * (ringLine * 1.2 + tickMask * 1.5);
    col += colSapphire * bladeGlow * 0.6;
    col += colWhite * shapeAudio(uAudioHigh) * bladeLine;
    
    // Safe zone mask for DJ logo preservation
    float centerMask = smoothstep(openRadius * 0.75, openRadius, r);
    col *= centerMask;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
