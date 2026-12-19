/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp topographic elevation contour lines on a pure pitch-black background with wide negative space for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float TWO_PI = 6.28318530718;

float noise(vec2 p) {
    return sin(p.x * 10.0) * cos(p.y * 10.0);
}

float fbm(vec2 p, vec2 tCircle) {
    float f = 0.0;
    float w = 0.5;
    for (int i = 0; i < 3; i++) {
        f += w * sin(p.x + tCircle.x) * cos(p.y + tCircle.y);
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.y += uv.y * uTilt;

    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    vec2 tCircle = vec2(cos(t), sin(t));

    vec2 p = uv * uScale + tCircle * 0.2;
    float h = fbm(p, tCircle) * 0.5 + 0.5;

    float scaledH = h * uLevels;
    float contour = abs(fract(scaledH) - 0.5) / max(fwidth(scaledH), 0.0001);
    float line = smoothstep(0.0, 1.2, 1.0 - contour);

    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    line += line * audioBoost * 1.5;

    vec3 col = mix(vec3(0.0, 0.8, 0.9), vec3(1.0, 0.8, 0.2), h) * line;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }

    gl_FragColor = vec4(col, alpha);
}
