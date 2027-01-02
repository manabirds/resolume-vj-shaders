/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking stereographically projected Hopf great circles weave a luminous hollow torus halo suspended in pure black while preserving an immaculate central dark sanctuary.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float audioBoost = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5);
    float a = atan(uv.y, uv.x);
    float ringDist = abs(r - (0.55 + 0.08 * audioBoost * sin(a * 6.0 + t)));
    float glow = uGlow / (ringDist * 40.0 + 0.1);
    vec3 col = vec3(0.05, 0.7, 0.9) * glow + vec3(0.8, 0.1, 0.9) * (glow * 0.5);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, lum), alpha);
}
