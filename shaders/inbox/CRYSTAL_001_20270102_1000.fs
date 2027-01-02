/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Sharp diagonal crystal cleavage planes pack the entire viewport like a faceted quartz cavern interior, splitting traveling illumination into crisp chromatic edge flashes and pinpoint diamond star sparkles.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 6.2831853);
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.2;
    
    vec2 q = fract(p) - 0.5;
    float facet = abs(q.x) + abs(q.y);
    float edge = abs(q.x - q.y);
    
    float highBoost = shapeAudio(uAudioHigh);
    float glint = pow(clamp(1.0 - edge * 3.0, 0.0, 1.0), 4.0) * uSparkle * (1.0 + highBoost * 2.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.4, 0.9) * (1.0 - facet);
    col += vec3(0.8, 0.95, 1.0) * glint;
    col += vec3(0.2, 0.9, 0.95) * sin(facet * 10.0 + t + vec3(0.0, 2.0, 4.0)) * 0.5;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
