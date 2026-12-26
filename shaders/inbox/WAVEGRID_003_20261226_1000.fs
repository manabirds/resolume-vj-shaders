/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A crisp forty-five-degree isometric wireframe sheet ripples under counter-propagating interference crests, illuminating intersecting grid nodes while dissolving smoothly into surrounding pitch-black margins. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    mat2 rot45 = mat2(0.7071, -0.7071, 0.7071, 0.7071);
    vec2 p = rot45 * uv * uScale;
    
    float aMid = shapeAudio(uAudioMid);
    float amp = uAmplitude * (1.0 + 3.0 * aMid);
    
    float wave1 = sin(p.x + t) * cos(p.y - t);
    float wave2 = sin(p.x * 1.5 - t * 1.3) * sin(p.y * 1.5 + t * 0.8);
    float h = (wave1 + wave2) * amp;
    
    vec2 gv = fract(p) - 0.5;
    float gridDist = min(abs(gv.x), abs(gv.y));
    float line = smoothstep(0.08, 0.0, gridDist - abs(h) * 0.2);
    
    vec2 nodeGv = abs(fract(p + 0.5) - 0.5);
    float nodeDist = length(nodeGv);
    float node = smoothstep(uNodeSize, 0.0, nodeDist - abs(h) * 0.1);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * line + vec3(0.8, 0.9, 1.0) * node;
    col *= smoothstep(0.75, 0.2, length(uv));
    
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
