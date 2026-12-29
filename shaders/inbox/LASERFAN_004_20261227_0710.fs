/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric bottom-edge laser fan emitters with N-fold kaleidoscopic angular sector folding and dark center logo safe zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

vec2 kaleidoSectorFold(vec2 p, float sectors) {
    float ang = atan(p.y, p.x);
    float rad = length(p);
    float sec = 6.28318530 / sectors;
    ang = mod(ang, sec);
    ang = abs(ang - 0.5 * sec);
    return vec2(cos(ang), sin(ang)) * rad;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME, 8.0) * 0.78539816339 * uSpeed;

    float highIn = max(audioHigh, uAudioHigh);
    float high = (highIn > 0.0001) ? pow(clamp(highIn, 0.0, 1.0), 2.5) : 0.0;

    float rCenter = length(uv);
    float centerSafeMask = smoothstep(0.36, 0.50, rCenter);

    vec2 symUv = vec2(abs(uv.x), uv.y);
    vec2 kUv = kaleidoSectorFold(uv, 6.0);
    vec3 col = vec3(0.0);

    for (int i = 0; i < 4; i++) {
        if (float(i) * 2.0 < uEmitterCount) {
            float idx = float(i);
            float ex = 0.14 + idx * 0.19;
            vec2 emitterPos = vec2(ex, -0.52);
            vec2 dVec = symUv - emitterPos;

            float dist = length(dVec);
            float upMask = smoothstep(-0.02, 0.06, dVec.y);
            float pan = sin(t + idx * 0.95) * 0.36;
            float ang = atan(dVec.x, max(dVec.y, 0.001)) - pan;

            float spreadMask = smoothstep(uFanSpread, uFanSpread * 0.45, abs(ang));
            float rays = 0.5 + 0.5 * cos(ang * uBeamDensity * 6.2831853 / max(uFanSpread, 0.2));
            float sharpRay = pow(max(rays, 0.0001), 16.0);
            float decay = exp(-dist * 1.45);

            float flash = 0.8 + high * 1.8;
            vec3 rayTint = mix(vec3(0.1, 0.95, 1.1), vec3(0.15, 1.05, 0.65), idx * 0.3);
            rayTint = mix(rayTint, vec3(1.0, 1.0, 1.05), sharpRay * 0.55);

            col += rayTint * sharpRay * spreadMask * upMask * decay * flash;
        }
    }

    float kRays = pow(max(0.5 + 0.5 * cos(atan(kUv.y, kUv.x) * uBeamDensity * 2.0 - t * 2.0), 0.0001), 12.0);
    float outerBand = smoothstep(0.42, 0.72, rCenter) * exp(-abs(rCenter - 0.62) * 3.5);
    col += vec3(0.18, 0.92, 0.95) * kRays * outerBand * (0.45 + high * 1.1);

    col *= centerSafeMask;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
