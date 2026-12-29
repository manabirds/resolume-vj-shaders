/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Fibonacci Phyllotaxis Spiral Nodes", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 2.0, "MIN": -5.0, "MAX": 5.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.1 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float audioKick = shapeAudio(audioBass);
    float centerMask = smoothstep(uCenterGap, uCenterGap + 0.1, r);
    float spiralWave = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t);
    float f = fwidth(spiralWave);
    float pattern = smoothstep(1.0 - uNodeSize, 1.0, abs(spiralWave));
    vec3 col = vec3(0.0, 0.8, 1.0) * pattern * (1.0 + audioKick * 2.0);
    col += vec3(0.9, 0.3, 1.0) * pow(pattern, 3.0) * 0.5;
    col *= centerMask;
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
