/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An intricate recursive web of mutually tangent circular rings nests inward toward an open central void designed for clean logo overlays.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0);
    vec2 p = uv * scale;
    float s = 1.0;
    for(int i = 0; i < 6; i++) {
        p = abs(p) / max(dot(p, p), 0.0001) - 1.0 + uFoldOffset;
        s *= 1.2;
    }
    float d = abs(length(p) - 1.0) / s;
    float aud = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float intensity = smoothstep(uGlow, 0.0, d) * (1.0 + aud * 2.0);
    vec3 col = vec3(1.0, 0.8, 0.2) * intensity;
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
