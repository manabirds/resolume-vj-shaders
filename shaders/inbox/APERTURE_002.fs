/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision Iris Shutter with Logo Safe Zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 6.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.9 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float kick = shapeAudio(uAudioLow);
    float high = shapeAudio(uAudioHigh);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float blades = floor(clamp(uBlades, 4.0, 12.0));
    float sector = 6.2831853 / blades;
    float rot = loopT * 0.5 + sin(loopT) * 0.2;
    float ma = mod(a - rot, sector) - 0.5 * sector;
    
    float openR = max(uOpenAmount, 0.35) + kick * 0.12;
    vec2 bladeNormal = vec2(cos(sector * 0.35), sin(sector * 0.35));
    vec2 pBlade = vec2(r * cos(ma), r * sin(ma));
    float dBlade = dot(pBlade, bladeNormal) - openR;
    float bladeLine = 1.0 - smoothstep(0.0, max(fwidth(dBlade) * 2.0, 0.003), abs(dBlade));
    
    float dEdge = r - openR;
    float edgeLine = 1.0 - smoothstep(0.0, max(fwidth(dEdge) * 2.0, 0.003), abs(dEdge));
    
    float ticks = cos(a * uTickDensity + loopT * 0.25);
    float tickRing = 1.0 - smoothstep(0.0, max(fwidth(r - 0.75) * 2.5, 0.004), abs(r - 0.75));
    float tickMarks = smoothstep(0.85, 0.98, ticks) * tickRing * smoothstep(openR + 0.05, openR + 0.1, r);
    
    vec3 colBlade = vec3(0.0, 0.85, 1.0) * bladeLine;
    vec3 colCore = vec3(0.9, 0.95, 1.0) * (bladeLine * 0.6 + edgeLine);
    vec3 colTick = vec3(0.2, 0.4, 0.95) * tickMarks * 1.5;
    
    float glow = (exp(-abs(dBlade) * 22.0) + exp(-abs(dEdge) * 18.0)) * uGlow * 0.4;
    vec3 colGlow = vec3(0.05, 0.4, 0.9) * glow * (1.0 + high * 0.8);
    
    vec3 col = colBlade + colCore + colTick + colGlow;
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
