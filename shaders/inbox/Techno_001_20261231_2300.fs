/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Heavy industrial metal structures glint under an orbiting 3D point light with sharp neon rim edges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
const float TWO_PI = 6.2831853;

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft) { return pow(clamp(rawFft, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float bass = shapedFft(uAudioBass);
    
    vec2 p = uv * uScale;
    vec2 grid = abs(fract(p - 0.5) - 0.5) / fwidth(p);
    float line = min(grid.x, grid.y);
    float gate = 1.0 - min(line, 1.0);
    
    vec3 normal = normalize(vec3(uv, 0.5 + 0.2 * sin(t)));
    vec3 lightPos = vec3(cos(t), sin(t), 1.5);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    
    vec3 gunmetal = vec3(0.15, 0.18, 0.22);
    vec3 neonRed = vec3(1.0, 0.2, 0.1);
    
    vec3 col = gunmetal * (diff + 0.2) + neonRed * spec * (1.0 + bass * 2.0) * uGlow;
    col += neonRed * gate * 0.5;
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
