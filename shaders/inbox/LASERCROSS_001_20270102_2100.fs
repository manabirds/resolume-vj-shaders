/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisscrossing stage laser beams fire from symmetrical corner emitters, creating brilliant white addition hotspots where the diagonal light vectors intersect.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.005, "MIN": 0.001, "MAX": 0.02 },
    { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const int NUM_BEAMS = 6;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed + phase * 6.2831853;
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    vec2 p = vec2(abs(uv.x), uv.y);
    
    for (int i = 0; i < NUM_BEAMS; i++) {
        float fi = float(i);
        float angle = (fi / float(NUM_BEAMS)) * 1.57079 - 0.78539 + sin(t * 0.5 + fi) * 0.2;
        vec2 dir = vec2(cos(angle), sin(angle));
        
        float d = abs(dot(p, vec2(-dir.y, dir.x)));
        float beamInt = uBeamWidth / (d + 0.001);
        
        vec3 bCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.9, 0.1, 1.0), fi / float(NUM_BEAMS));
        col += bCol * beamInt * uGlow * (0.8 + aLow * 1.2);
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
