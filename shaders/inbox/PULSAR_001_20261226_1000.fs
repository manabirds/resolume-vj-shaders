/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric shockwave rings, symmetric rotating energy beams, and a brilliant star core radiate outward from a pitch-black center.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopP = mod(TIME * uSpeed * 0.15, 1.0);
    float t = loopP * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    // Expanding Shockwave Rings
    float ringArg = r * uRingFreq - t * 4.0;
    float shock = pow(max(sin(ringArg), 0.0), 8.0);
    col += vec3(0.0, 0.8, 1.0) * shock * (0.8 + 1.5 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    
    // Symmetric Rotating Beams
    float beamRot = theta - t * 0.5;
    float beam = pow(abs(cos(beamRot * uBeamCount)), uBeamTightness);
    col += vec3(0.9, 0.95, 1.0) * beam * smoothstep(0.6, 0.0, r);
    
    // Star Core Glow
    float core = 0.02 / max(r, 0.005);
    col += vec3(0.7, 0.9, 1.0) * core * (1.0 + 2.0 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    
    // Tonemap & Black floor
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
