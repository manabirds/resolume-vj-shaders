/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked symmetrical V-shaped laser frames flank the outer edges of the display, firing synchronized light pulses inward while leaving a wide central safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.05, "MAX": 0.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.2, "MAX": 0.6 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = TIME * uSpeed * uDirection + phase * 6.2831853;
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 foldUV = vec2(abs(uv.x), uv.y);
    vec3 col = vec3(0.0);
    
    if (foldUV.x > uCenterGap) {
        float d = abs(foldUV.y - abs(foldUV.x - uCenterGap) * uSlope + t);
        float pattern = mod(d, uSpacing);
        float line = 0.003 / (pattern + 0.002);
        
        col = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), foldUV.x);
        col += vec3(1.0, 1.0, 1.0) * smoothstep(0.01, 0.0, pattern);
        col *= line * uGlow * (1.0 + aLow * 1.5);
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
