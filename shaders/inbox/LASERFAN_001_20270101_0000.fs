/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric upward laser beam fans fan out from bottom-edge emitters, painting sharp colored geometric sheets across the dark room.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec2 p = uv;
    p.y += 0.5;
    
    float accum = 0.0;
    for (int i = 0; i < 4; i++) {
        if (float(i) * 2.0 < uEmitterCount) {
            float offset = (float(i) - 1.5) * 0.25;
            vec2 emitterPos = vec2(offset, 0.0);
            vec2 dir = p - emitterPos;
            float angle = atan(dir.x, dir.y);
            float fan = sin(angle * uBeamDensity + t * (float(i) + 1.0));
            float intensity = smoothstep(uFanSpread, 0.0, abs(angle)) / (length(dir) + 0.2);
            accum += abs(fan) * intensity;
        }
    }
    
    float audioShp = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0, 0.9, 1.0) * accum * (0.8 + 1.5 * audioShp);
    col += vec3(0.2, 1.0, 0.4) * accum * 0.5;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
