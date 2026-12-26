/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An overhead planar honeycomb lattice flashes along quantized hexagonal wavefronts as radial energy rings ignite crisp cell borders and fade into wide pitch-black outer space. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec2 p = uv * uScale;
    p.x *= 1.15;
    
    vec2 a = mod(p, vec2(1.0, 1.73205)) - vec2(0.5, 0.866025);
    vec2 b = mod(p - vec2(0.5, 0.866025), vec2(1.0, 1.73205)) - vec2(0.5, 0.866025);
    vec2 hexP = dot(a, a) < dot(b, b) ? a : b;
    
    float hexDist = max(dot(abs(hexP), normalize(vec2(1.0, 1.73205))), abs(hexP.x));
    float edge = smoothstep(uEdgeWidth + 0.01, uEdgeWidth, hexDist);
    
    float aMid = shapeAudio(uAudioMid);
    float wave = sin(length(uv) * 10.0 - t * 3.0 + uWaveMode * 6.28) * 0.5 + 0.5;
    
    vec3 col = vec3(0.1, 0.8, 1.0) * edge * (0.5 + wave * 1.5) * (1.0 + 2.0 * aMid);
    col *= smoothstep(0.9, 0.4, length(uv));
    
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
