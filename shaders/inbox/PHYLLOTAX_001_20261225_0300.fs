/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Golden-ratio Fibonacci phyllotaxis spiral of glowing diamond nodes.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.141592653589793;

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;

    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float loopProg = mod(TIME * speed * 0.1, 1.0);
    float t = loopProg * 2.0 * PI;

    float aAudio = shapeAudio(audioBass * 0.7 + uAudioLow * 0.3);

    float spiral = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t);
    float node = smoothstep(uGlow * uNodeSize, 0.0, abs(spiral) * r);

    node *= smoothstep(uCenterGap, uCenterGap + 0.1, r);
    node *= smoothstep(1.5, 0.5, r);

    vec3 col = vec3(0.0);
    vec3 colCyan = vec3(0.1, 0.8, 1.0);
    vec3 colViolet = vec3(0.7, 0.1, 1.0);
    vec3 colWhite = vec3(1.0);

    col += colCyan * node * (1.5 + aAudio * 2.0);
    col += colViolet * node * 0.7;
    col += colWhite * pow(node, 2.0) * (2.0 + aAudio);

    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;

    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
