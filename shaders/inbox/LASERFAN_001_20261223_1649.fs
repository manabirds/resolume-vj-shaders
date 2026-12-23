/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric Upward Laser Beam Fans from Bottom Emitters",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * TWO_PI / 8.0;
    float highPulse = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

    vec2 p = vec2(abs(uv.x), uv.y);
    vec3 col = vec3(0.0);

    // 4 Emitter pairs = 8 total
    for (int i = 0; i < 4; i++) {
        if (float(i) * 2.0 >= uEmitterCount) continue;
        float fi = float(i);
        vec2 emitter = vec2(0.12 + fi * 0.16, -0.5);
        vec2 ray = p - emitter;

        if (ray.y > 0.0) {
            float angle = atan(ray.x, ray.y);
            float dist = length(ray);
            
            // Oscillating fan rotation
            float sweep = sin(t * 1.5 + fi * 1.2) * uFanSpread * 0.5;
            float beamPattern = sin((angle - sweep) * uBeamDensity);
            
            // Sharp beam filaments
            float laser = pow(max(0.0, beamPattern), 16.0);
            float falloff = exp(-dist * 1.5);

            vec3 beamColor = mix(vec3(0.0, 1.0, 0.8), vec3(0.1, 1.0, 0.3), sin(fi + t) * 0.5 + 0.5);
            col += (beamColor * laser + vec3(1.0) * pow(laser, 4.0)) * falloff;
        }
    }

    col *= (1.0 + highPulse * 2.5);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
