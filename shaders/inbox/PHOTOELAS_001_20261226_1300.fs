/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Circular polariscope isochromatic fringe rings produce rainbow stress patterns along the viewport edges while keeping the center dark.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float stress = sin(r * uFringeFreq - tCircle.x * 3.0);
    vec3 fringeColor = 0.5 + 0.5 * cos(6.2831853 * (stress * vec3(1.0, 1.15, 1.32) + vec3(0.0, 0.3, 0.6)));
    
    vec3 col = fringeColor * uGlow;
    
    // Center safe zone enforcement
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    col *= centerMask;
    
    // Black floor clipping
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, lum);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
