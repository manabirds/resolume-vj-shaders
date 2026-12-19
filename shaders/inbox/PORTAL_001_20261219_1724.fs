/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite mirror polygonal neon portal overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdRegularPolygon(vec2 p, float r, float n) {
    float an = 3.14159265 / n;
    float he = r * cos(an);
    float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
    return length(p) * cos(bn) - he;
}

vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float audioBoost = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    float sides = floor(uSides);

    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float fTime = fract(fi / 12.0 - loopProgress);
        float scale = exp(-fTime * 3.8) * (1.2 + audioBoost * 0.4);
        if (scale < 0.01) continue;

        float rotAngle = fi * uTwist + loopProgress * 6.2831853 * 0.5;
        mat2 rot = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
        vec2 p = (rot * uv) / scale;

        float d = abs(sdRegularPolygon(p, 0.6, sides));
        float glow = (uFrameWidth / scale) / (d + 0.002);
        glow *= smoothstep(0.0, 0.2, fTime) * smoothstep(1.0, 0.7, fTime);

        vec3 frameCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.1, 1.0), fract(fi * 0.2 + loopProgress));
        frameCol = mix(frameCol, vec3(1.0), clamp(glow * 0.15, 0.0, 1.0));
        col += frameCol * glow;
    }

    col = col / (col + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    col = rotateHue(col, hueShift);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
