/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGateOpen", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uBevel", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

    float slide = (uGateOpen + audio * 0.25) * (0.8 + 0.2 * sin(t));
    vec2 pLeft = uv - vec2(-slide - 0.5, 0.0);
    vec2 pRight = uv - vec2(slide + 0.5, 0.0);

    float dL = sdBox(pLeft, vec2(0.5, 0.8));
    float dR = sdBox(pRight, vec2(0.5, 0.8));
    float dGates = min(dL, dR);

    vec3 col = vec3(0.0);
    if (dGates < 0.0) {
        float edgeDist = -dGates;
        vec2 normal = normalize(vec2(dL < dR ? pLeft.x : pRight.x, uv.y));
        vec3 lightPos = vec3(cos(t) * 0.6, sin(t) * 0.4, 0.6);
        vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
        float diff = max(dot(vec3(normal, 0.7), lightDir), 0.15);
        float metal = fract(uv.y * 80.0) * 0.15;
        col = vec3(0.2, 0.22, 0.25) * (diff + metal);
        col += vec3(0.0, 0.9, 1.0) * smoothstep(uBevel, 0.0, edgeDist) * 1.5;
    }

    float rimLaser = 0.004 / (abs(dGates) + 0.005);
    col += vec3(1.0, 0.05, 0.2) * rimLaser * (1.0 + audio * 2.0);

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
