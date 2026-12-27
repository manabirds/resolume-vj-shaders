/*{ "ISFVSN": "2.0", "TYPE": "RENDER", "DESCRIPTION": "Tiered six-pointed wireframe star lattices float in crisp axial parallax over pitch-black space, rotating in gentle harmonic opposition with rhythmic breathing expansions along sharp luminous ribs.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.8, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    uv *= uScale;
    vec3 col = vec3(0.0);
    for (int i = 1; i <= 3; i++) {
        float fi = float(i);
        float ang = t * (0.2 * fi - 0.1);
        mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
        vec2 p = rot * uv * (1.0 + 0.3 * fi + 0.1 * sin(t + fi));
        float an = atan(p.y, p.x);
        float r = length(p);
        float hex = cos(an * 6.0);
        float d = abs(r - (0.4 + 0.2 * hex + 0.05 * pow(clamp(uAudioBass, 0.0, 1.0), 2.5)));
        float lineIntensity = 0.008 / (d + 0.005);
        vec3 layerCol = mix(vec3(0.1, 0.8, 0.95), vec3(0.8, 0.2, 0.9), fi / 3.0);
        col += layerCol * lineIntensity * uGlow / fi;
    }
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
