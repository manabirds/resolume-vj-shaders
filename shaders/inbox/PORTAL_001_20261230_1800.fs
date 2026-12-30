/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An infinite-mirror polygonal neon portal spirals endlessly inward toward a central black void with crisp glowing geometric frames.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 }, { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float polygonSDF(vec2 p, float sides) {
    float a = atan(p.x, p.y) + 3.14159265;
    float b = 6.2831853 / sides;
    return cos(floor(0.5 + a / b) * b - a) * length(p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 6.2831853);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    float sides = floor(uSides + 0.5);

    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float scale = exp(-fract(fi / 12.0 - t * 0.1) * 3.0);
        float ang = fi * uTwist + t;
        mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
        vec2 p = rot * uv * scale;

        float d = polygonSDF(p, sides) - 0.4;
        float ring = smoothstep(uFrameWidth, 0.0, abs(d));
        col += ring * mix(vec3(0.0, 0.7, 1.0), vec3(0.8, 0.1, 1.0), fi / 12.0);
    }

    col *= (1.0 + audio * 1.5);
    col = col / (1.0 + col);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
