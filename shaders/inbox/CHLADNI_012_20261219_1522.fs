/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
#define PI 3.14159265

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    
    float n = uModeN + sin(t) * audioMod;
    float m = uModeM + cos(t) * audioMod;
    
    float x = uv.x;
    float y = uv.y;
    
    float f = 1.0 * sin(n * PI * x) * sin(m * PI * y) + 1.0 * sin(m * PI * x) * sin(n * PI * y);
    float line = smoothstep(uLineWidth, 0.0, abs(f));
    
    vec3 col = vec3(0.0);
    vec3 tint = vec3(0.2 + 0.8 * sin(hueShift * 6.283), 0.6 + 0.4 * cos(hueShift * 6.283), 1.0);
    
    col += tint * line * (1.0 + audioMod * 2.0);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, clamp(luma, 0.0, 1.0));
}
