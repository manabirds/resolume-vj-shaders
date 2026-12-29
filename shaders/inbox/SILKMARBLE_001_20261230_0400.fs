/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Opalescent silk ribbons swirl across the full frame in smooth folding waves with pearlescent specular highlights and deep iridescent color shifts.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float low = shapeAudio(audioLow);
    
    vec2 q = vec2(sin(uv.x + t), cos(uv.y - t));
    vec2 r = vec2(sin(uv.y + q.x * uWarpDepth), cos(uv.x - q.y * uWarpDepth));
    float f = sin(uv.x + r.x + t) * cos(uv.y + r.y - t);
    
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (f + vec3(0.0, 0.33, 0.67)));
    col += vec3(0.2, 0.5, 0.8) * abs(f) * uSheen * (1.0 + low);
    
    gl_FragColor = vec4(col, 1.0);
}
