/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A hypnotic Op-Art optical illusion renders curving spherical lens arcs that warp space rhythmically around an open black center.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float r2 = dot(uv, uv);
    float bulgeFactor = 1.0 + uBulge * r2 + 0.15 * shapeAudio(uAudioLow) * sin(TIME * 3.0);
    vec2 bulgedUv = uv * bulgeFactor;
    
    float r = length(bulgedUv);
    float theta = atan(bulgedUv.y, bulgedUv.x);
    
    float loopP = mod(TIME * uSpeed * 0.25, 1.0);
    float tAnim = loopP * 6.2831853;
    
    float arcWave = sin(r * uArcFreq - tAnim + theta * 3.0);
    float aa = fwidth(arcWave);
    float lineMask = smoothstep(0.0, aa * 1.5, abs(arcWave) - 0.7);
    
    vec3 col = vec3(0.0);
    vec3 iceWhite = vec3(0.9, 0.95, 1.0);
    vec3 electricCyan = vec3(0.0, 0.9, 1.0);
    vec3 uvViolet = vec3(0.5, 0.2, 0.9);
    
    float pattern = 1.0 - lineMask;
    col += iceWhite * pattern * uGlow;
    col += electricCyan * pattern * (0.5 + 0.5 * sin(theta * 2.0 + tAnim));
    col += uvViolet * smoothstep(0.4, 0.8, r) * 0.8;
    
    // Center dim / logo safe
    float centerMask = smoothstep(0.1, 0.35 + uCenterDim * 0.2, r);
    col *= centerMask;
    
    // Tonemap & Black floor
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
