/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Twin magnetic poles churn iterated sine-folded plasma ribbons into a blazing full-frame psychedelic canopy driven by high-velocity turbulent advection.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    vec2 p = uv * uScale;
    for(int i=0; i<3; i++) {
        p.x += sin(p.y + t + float(i)) * 0.5;
        p.y += cos(p.x - t + float(i)) * 0.5;
    }
    
    vec3 col = vec3(sin(p.x + hueShift * 6.28), cos(p.y + hueShift * 6.28), sin(p.x + p.y));
    col = abs(col) * uGlow;
    
    gl_FragColor = vec4(col, 1.0);
}
