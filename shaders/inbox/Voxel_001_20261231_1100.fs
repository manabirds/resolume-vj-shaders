/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer2 / Structural Field] An endless diagonal carpet of crisp axonometric cubes ripples smoothly across an analytical hexagonal grid, exposing sharply separated lit tops and shaded flanks as interfering standing waves heave modular monolith heights up and down in rhythmic architectural swells.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lp = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = lp * 6.2831853;
    float bass = shapeAudio(audioLow);
    
    uv *= uScale;
    vec2 id = floor(uv);
    vec2 f = fract(uv) - 0.5;
    
    float wave = sin(id.x * 0.5 + t) + cos(id.y * 0.5 - t) + bass * 2.0;
    float box = max(abs(f.x), abs(f.y));
    float shade = smoothstep(0.5, 0.4, box) * (0.5 + 0.5 * wave);
    
    vec3 col = mix(vec3(0.05, 0.15, 0.3), vec3(0.0, 0.9, 0.8), shade) * uGlow;
    gl_FragColor = vec4(col, 1.0);
}
