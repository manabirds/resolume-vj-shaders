/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp laser scan beams sweep across the void, casting stretched volumetric light streaks against the black.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for (float i = 0.0; i < 16.0; i++) {
        if (i >= uBeamCount) break;
        float angle = i * 0.785398 + sin(t * 0.2 + i) * uSpread;
        vec2 dir = vec2(cos(angle), sin(angle));
        float d = abs(dot(uv, vec2(-dir.y, dir.x)));
        float beam = exp(-d * uSharpness) * (0.5 + 0.5 * sin(t + i + bass * 3.0));
        col += vec3(0.1, 0.9, 1.0) * beam;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
