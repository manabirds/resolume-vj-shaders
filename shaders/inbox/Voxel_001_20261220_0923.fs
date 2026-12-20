/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D Isometric Voxel Cube Field Wave [Layer2]",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 18.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec4 hexGrid(vec2 p) {
    vec2 s = vec2(1.0, 1.7320508);
    vec2 h = s * 0.5;
    vec2 a = mod(p, s) - h;
    vec2 b = mod(p - h, s) - h;
    vec2 gv = dot(a, a) < dot(b, b) ? a : b;
    vec2 id = p - gv;
    return vec4(gv, id);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));

    vec2 isoP = uv * gridScale;
    float wave = sin(dot(isoP, vec2(0.4, 0.3)) + tCirc.x * 2.0) * waveHeight;
    isoP.y -= wave;

    vec4 h = hexGrid(isoP);
    vec2 p = h.xy;

    float a = atan(p.y, p.x);
    float r = length(p);

    int face = 0;
    float shade = 0.2;
    if (p.y > 0.0 && abs(p.x) < p.y * 1.7320508 * 0.5) {
        face = 0;
        shade = 0.85;
    } else if (p.x < 0.0) {
        face = 1;
        shade = 0.45;
    } else {
        face = 2;
        shade = 0.3;
    }

    float d1 = abs(p.x * 1.7320508 + p.y);
    float d2 = abs(-p.x * 1.7320508 + p.y);
    float d3 = abs(p.y);
    float edge = min(min(abs(d1 - 0.866), abs(d2 - 0.866)), d3);
    float edgeLine = smoothstep(0.04, 0.0, edge);

    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 magenta = vec3(1.0, 0.15, 0.8);
    vec3 amber = vec3(1.0, 0.6, 0.1);

    float palMix = sin(h.z * 0.3 + h.w * 0.2 + tCirc.y * 1.5 + hueShift * 6.28) * 0.5 + 0.5;
    vec3 baseNeon = mix(mix(cyan, magenta, palMix), amber, sin(t + h.z * 0.5) * 0.5 + 0.5);

    vec3 faceCol = vec3(0.02, 0.03, 0.05) + baseNeon * shade * 0.3;
    faceCol += baseNeon * edgeLine * edgeGlow * (1.0 + 1.5 * audioBass);

    faceCol = faceCol / (1.0 + faceCol * 0.5);
    gl_FragColor = vec4(faceCol, 1.0);
}
