/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Faceted Crystal Main Visual Loop",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float TWO_PI = 6.28318530718;

vec2 foldCell(vec2 p) {
    p = fract(p) - 0.5;
    if (p.x + p.y > 0.0) p = -p.yx;
    return p;
}

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
    vec2 tRot = vec2(cos(loopT), sin(loopT));
    mat2 rot = mat2(tRot.x, -tRot.y, tRot.y, tRot.x);
    vec2 p = rot * uv * uScale;

    vec2 id = floor(p);
    vec2 g = foldCell(p);
    float h = hash21(id);

    vec3 n = normalize(vec3(g * 2.0, 0.45));
    vec3 lightDir = normalize(vec3(tRot.x * 0.8, tRot.y * 0.8, 1.0));
    float diff = max(dot(n, lightDir), 0.0);
    vec3 ref = reflect(-lightDir, n);
    float spec = pow(max(dot(ref, vec3(0.0, 0.0, 1.0)), 0.0), 32.0);

    float highBoost = 1.0 + 3.0 * pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float glint = pow(spec, 4.0) * uSparkle * highBoost;

    vec3 col = vec3(0.0);
    col.r = diff * 0.6 + sin(h * 6.28 + uDispersion * 10.0) * 0.4;
    col.g = diff * 0.8 + sin(h * 6.28) * 0.4;
    col.b = diff * 1.0 + sin(h * 6.28 - uDispersion * 10.0) * 0.5;
    col = mix(vec3(0.04, 0.1, 0.25), col, 0.85) + vec3(1.0) * glint;

    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    gl_FragColor = vec4(col, 1.0);
}
