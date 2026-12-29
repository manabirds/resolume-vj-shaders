/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial glowing optical fiber strands with center logo safe zone and audio pulses.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 }, { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.141592653589793;

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float loopProg = mod(TIME * speed * 0.2, 1.0);
    float t = loopProg * 2.0 * PI;

    float aAudio = shapeAudio(audioBass * 0.7 + uAudioLow * 0.3);
    float pulse = sin(t * uPulseRate - r * 10.0 + aAudio * 3.0);

    float sector = 2.0 * PI / uFiberCount;
    float id = floor(theta / sector);
    float localTheta = mod(theta, sector) - sector * 0.5;

    float curve = localTheta + uTipCurl * sin(r * 5.0 - t);
    float fiber = smoothstep(uGlow * 2.0, 0.0, abs(curve) * r);

    fiber *= smoothstep(uCenterGap, uCenterGap + 0.1, r);
    fiber *= smoothstep(1.2, 0.4, r);

    vec3 col = vec3(0.0);
    vec3 colCyan = vec3(0.1, 0.8, 1.0);
    vec3 colEmerald = vec3(0.1, 1.0, 0.6);
    vec3 colWhite = vec3(1.0);

    float colorMix = fract(id * 0.1618 + t * 0.1);
    vec3 baseCol = mix(colCyan, colEmerald, colorMix);

    col += baseCol * fiber * (1.0 + pulse * 0.5 + aAudio * 2.0);
    
    float tipSpark = smoothstep(0.02, 0.0, abs(r - (0.4 + 0.3 * fract(id * 0.38 + t * 0.5)))) * step(uCenterGap, r);
    col += colWhite * tipSpark * (2.0 + aAudio * 3.0);

    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;

    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
