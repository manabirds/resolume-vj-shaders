/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated dual-axis ILDA galvanometer laser scan wings trace razor-sharp mirrored geometric segments with hot white dwell points at every vertex.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x); // Mirror X symmetry
    uv *= uSpread;
    
    float loopP = mod(TIME * uSpeed * 0.2, 1.0);
    float t = loopP * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    // Geometric vector wings scan simulation
    vec2 pA = vec2(0.1, -0.4);
    vec2 pB = vec2(0.5 + 0.1 * sin(t), 0.2 + 0.2 * cos(t));
    vec2 pC = vec2(0.2, 0.5);
    
    vec2 pa = uv - pA, ba = pB - pA;
    float h1 = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    float d1 = length(pa - ba * h1);
    float dwell1 = exp(-length(uv - pB) * 25.0) * uDwell;
    
    vec2 pb = uv - pB, bc = pC - pB;
    float h2 = clamp(dot(pb, bc) / max(dot(bc, bc), 1e-5), 0.0, 1.0);
    float d2 = length(pb - bc * h2);
    float dwell2 = exp(-length(uv - pC) * 25.0) * uDwell;
    
    float lineDist = min(d1, d2);
    float laser = 0.002 / max(lineDist, 0.0005);
    
    col += vec3(0.0, 0.9, 1.0) * laser * uGlow;
    col += vec3(1.0, 0.95, 0.9) * (dwell1 + dwell2) * 2.0;
    
    // Tonemap & Black floor
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
