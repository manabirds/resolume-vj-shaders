/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "starSize", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 } ] }*/

uniform vec2 RENDERSIZE;
uniform float TIME;
uniform float speed;
uniform float hueShift;
uniform float glowIntensity;
uniform float starSize;
uniform float density;

vec3 hsl2rgb(vec3 c) {
    vec3 rgb = clamp(abs(mod(c.x*6.0+vec3(0.0,4.0,2.0),6.0)-3.0)-1.0, 0.0, 1.0);
    return c.z + c.y * (rgb-0.5)*(1.0-abs(2.0*c.z-1.0));
}

float sdStar(vec2 p, float r, int n, float m) {
    float an = 3.14159265 / float(n);
    float en = 3.14159265 / m;
    vec2 acs = vec2(cos(an), sin(an));
    vec2 ecs = vec2(cos(en), sin(en));
    float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
    p = length(p) * vec2(cos(bn), abs(sin(bn)));
    p -= r * acs;
    p += ecs * clamp(-dot(p, ecs), 0.0, r * acs.y / ecs.y);
    return length(p) * sign(p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 st = uv * density;
    vec2 id = floor(st);
    vec2 f = fract(st) - 0.5;
    
    float t = TIME * speed * 0.5;
    vec3 col = vec3(0.0);
    
    for(int y=-1; y<=1; y++) {
        for(int x=-1; x<=1; x++) {
            vec2 offset = vec2(float(x), float(y));
            vec2 nId = id + offset;
            vec2 p = f - offset;
            
            float randVal = fract(sin(dot(nId, vec2(12.9898, 78.233))) * 43758.5453);
            float dt = t + randVal * 6.2831;
            
            p.y += sin(dt) * 0.2;
            p.x += cos(dt * 0.7) * 0.2;
            
            float d = sdStar(p, starSize, 5, 2.0);
            float glow = smoothstep(0.1, 0.0, abs(d)) * glowIntensity;
            
            float hue = fract(randVal + hueShift + TIME * 0.05);
            vec3 starCol = hsl2rgb(vec3(hue, 0.9, 0.7));
            
            col += starCol * glow * (0.5 + 0.5 * sin(dt * 2.0));
        }
    }
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, dot(col, vec3(0.299, 0.587, 0.114)));
}