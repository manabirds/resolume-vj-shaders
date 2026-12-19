/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High contrast laser moire interference pattern",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioFFT + audioHigh, 0.0, 1.0), 2.5) * 1.5;

    float angle = loopT * 0.5;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 rotUv = rot * uv;

    vec2 c1 = vec2(sin(loopT) * uOffset * 0.3, cos(loopT) * uOffset * 0.3);
    vec2 c2 = -c1;

    float d1 = length(uv - c1);
    float d2 = length(uv - c2);
    float density = uDensity * (1.0 + audioBoost * 0.4);

    float w1 = sin(d1 * density - loopT * 2.0);
    float w2 = sin(d2 * density + loopT * 2.0);
    float grid = sin(rotUv.x * density * 0.8);

    float interference = (w1 + w2) * 0.5 * grid;
    float beam = exp(-abs(interference) * uSharpness);
    beam = smoothstep(0.1, 0.8, beam);

    float vig = smoothstep(1.0, 0.3, length(uv));
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.7), sin(d1 * 4.0 - loopT) * 0.5 + 0.5);
    col *= beam * vig * 1.4;

    col = rotateHue(col, hueShift);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
