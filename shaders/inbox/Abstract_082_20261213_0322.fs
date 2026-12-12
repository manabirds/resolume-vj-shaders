/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/
vec3 palette( in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d ) {
    return a + b*cos( 6.28318*(c*t+d) );
}

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(sin(t), cos(t)) * 0.2;
    
    uv *= scale;
    uv += tCircle;
    
    vec2 uv0 = uv;
    vec3 finalColor = vec3(0.0);
    
    for (float i = 0.0; i < 3.0; i++) {
        uv = fract(uv * 1.2) - 0.5;
        
        float d = length(uv) * exp(-length(uv0));
        
        vec3 col = palette(length(uv0) + i*0.3 + hueShift + t*0.1, 
                           vec3(0.5,0.5,0.5),
                           vec3(0.5,0.5,0.5),
                           vec3(1.0,1.0,1.0),
                           vec3(0.0,0.33,0.67));
                           
        d = sin(d*complexity + t + (audioBass * 0.5)) / 8.0;
        d = abs(d);
        
        d = pow(0.01 / d, 1.2);
        
        finalColor += col * d;
    }
    
    finalColor *= primaryColor.rgb * glowIntensity;
    finalColor += vec3(audioHigh * 0.1, audioMed * 0.15, audioBass * 0.2);
    
    gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
