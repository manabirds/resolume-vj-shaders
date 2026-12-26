/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Crisscrossing surface swells focus razor-bright overlapping light webs onto a submerged plane through four octaves of trigonometric warping and offset RGB chromatic dispersion.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv * uScale;
    vec2 q = p;
    
    for(int i = 0; i < 3; i++) {
        q += sin(p.yx * uWarp + t + float(i)) * 0.5;
    }
    
    float d = length(sin(q) + cos(q));
    float c = pow(1.0 / (abs(d) + 0.05), uGlow) * (1.0 + audioMod * 1.5);
    
    vec3 col = vec3(0.0);
    col.r = pow(1.0 / (abs(length(sin(q + uDispersion) + cos(q))) + 0.05), uGlow);
    col.g = c;
    col.b = pow(1.0 / (abs(length(sin(q - uDispersion) + cos(q))) + 0.05), uGlow);
    
    col *= vec3(0.2, 0.8, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
