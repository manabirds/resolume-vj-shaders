/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An envelope-triggered vector oscilloscope loop inside subtle curved-glass distortion springs smoothly between a pure ring and a flared curved star, orbiting a guaranteed dark center void. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if(r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float angle = atan(uv.y, uv.x);
    float audioEnv = pow(clamp(uAudioGain, 0.0, 1.0), 2.5);
    float effectiveMorph = clamp(uMorph + audioEnv * 0.3 * tCircle.x, 0.0, 1.0);
    float starRadius = 0.3 + 0.08 * cos(angle * uPoints + t * 2.0);
    float targetRadius = mix(0.32, starRadius, effectiveMorph);
    float dist = abs(r - targetRadius);
    float lineCore = smoothstep(0.03, 0.001, dist) * uGlow;
    float ghost1 = smoothstep(0.08, 0.02, abs(r - (targetRadius + 0.04))) * 0.4;
    float ghost2 = smoothstep(0.12, 0.04, abs(r - (targetRadius + 0.08))) * 0.15;
    vec3 col = vec3(1.0, 0.7, 0.28) * lineCore + vec3(0.13, 0.83, 0.93) * (ghost1 + ghost2);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, lum), alpha);
}
