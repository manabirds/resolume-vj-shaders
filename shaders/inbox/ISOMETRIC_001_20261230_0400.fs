/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sparse hollow diamond wireframe modules ascend and descend in staggered matrix columns over absolute darkness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 0.9 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    vec2 ip = floor(p * uCellDensity);
    vec2 fp = fract(p * uCellDensity) - 0.5;
    float h = fract(sin(dot(ip, vec2(12.9898, 78.233))) * 43758.5453);
    if (h < uFillDropout) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float wave = sin((ip.x - ip.y) * 0.5 + t * uDirection + audio * 3.0);
    float mask = smoothstep(uWaveWidth, 0.0, abs(wave));
    float d = max(abs(fp.x), abs(fp.y));
    float edge = smoothstep(0.48, 0.5, d) - smoothstep(0.42, 0.46, d);
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.9, 1.0), wave * 0.5 + 0.5) * edge * mask * (uGlow + audio);
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
